using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{

    public static GameManager instance;
    
    [Header("---- KÜP YÖNETÝMÝ")]
    [SerializeField] GameObject[] _Kupler;
    int _AktifKupIndex; // Havuzdaki küplere eriþmek için

    [SerializeField] GameObject[] _kupSoketleri;
    int _AktifKupSoketIndex;

    [SerializeField] Transform[] _Carpistiricilar;

    [SerializeField] KameraTakip _KameraTakip;

    public float _kupGelisHizi;

    bool _DokunmaAktif;
    public int _ToplananKupSayisi;
    bool _OyunBittiMi;
    int _SahneIndex;

    [Header("---- UI YÖNETÝMÝ")]
    [SerializeField] GameObject[] Paneller;
    [SerializeField] TextMeshProUGUI bestScoreText;


    [Header("---- SES YÖNETÝMÝ")]
    [SerializeField] AudioSource[] Sesler;
    [SerializeField] Image[] ButonGorselleri;
    [SerializeField] Sprite[] SpriteObjeleri;

    private void Awake()
    {
        Application.targetFrameRate = 60;
        SahneIlkIslemleri();
        _SahneIndex = SceneManager.GetActiveScene().buildIndex;
        // Daha önce oluþturulmadýysa oluþtur.
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            // Oluþturulduysa sil.
            Destroy(instance);
        }
    }

    void Update()
    {
        // --------------------- DOKUNMA SÝSTEMÝ ---------------------

        // Multi-touch'ý (çoklu dokunmayý) engelliyorum. Sadece bir parmak ekrana dokunduðunda çalýþýr.
        if (Input.touchCount > 0 && Input.touchCount == 1 && _DokunmaAktif && !_OyunBittiMi)
        {
            // Ekrana yapýlan ilk dokunmayý alýr.
            Touch touch = Input.GetTouch(0);

            if(PlayerPrefs.HasKey("OyunSes"))
            {
                PlayerPrefs.SetInt("OyunSes", 1);
                PlayerPrefs.SetInt("EfektSes", 1);
            }


            // Dokunmanýn yeni baþladýðý aný kontrol eder.
            if (touch.phase == TouchPhase.Began)
            {
                // Bu kýsým, oyun baþladýðýnda henüz bir küp yokken kodun çalýþmasýný engeller.
                // Aktif küpün index'i 0'dan farklýysa (yani en az bir küp varsa) çalýþýr.
                if (_AktifKupIndex != 0)
                {
                    // Önceki küpün (bir önceki oluþan küp) hareketini durdurur.
                    _Kupler[_AktifKupIndex - 1].GetComponent<CubeScripts>()._HareketEdebilirMi = false;

                    // Önceki küp için yerçekimini açar, böylece küp aþaðý doðru düþmeye baþlar.
                    _Kupler[_AktifKupIndex - 1].GetComponent<Rigidbody>().useGravity = true;
                    
                    // Küp Koyma Sesi
                    Sesler[3].Play();

                    // Dokunma sistemini pasif hale getirir. Bu, yeni bir küp oluþana kadar dokunma olaylarýnýn iþlenmesini durdurur.
                    _DokunmaAktif = false;

                    // Küp diktikçe kamera oraya odaklanacak.
                    _KameraTakip.hedef = _Kupler[_AktifKupIndex - 1].transform;
                }
            }
        }
    }

    public void OyunBitti()
    {
        Sesler[2].Play();
        _OyunBittiMi = true;
        
        // Yeni best score atamasý
        if(_ToplananKupSayisi > PlayerPrefs.GetInt("BestScore"))
        {
            PlayerPrefs.SetInt("BestScore", _ToplananKupSayisi);
        }
        bestScoreText.text = PlayerPrefs.GetInt("BestScore").ToString();
        Sesler[2].Play();
        PanelAc(3);
        Time.timeScale = 0; // Oyun direkt olarak durur.
    }

    public void YeniKupGelsin()
    {
        // --------------------------- KÜP GELME SÝSTEMÝ ---------------------------

        // Oyun aktifse
        if (!_OyunBittiMi)
        {
            // Oyun baþlangýçta deðilse
            if(_AktifKupIndex!=0)
            {
                _Kupler[_AktifKupIndex - 1].tag = "Untagged";
            }

            // Küpün doðacaðý yeri ayarlýyorum kýsacasý
            // Küpler havuzundaki o anki küpün pozisyon ve rotasyonunu ayarlýyorum => 
            _Kupler[_AktifKupIndex].transform.SetPositionAndRotation(_kupSoketleri[_AktifKupSoketIndex].transform.position,
            _kupSoketleri[_AktifKupSoketIndex].transform.rotation);

            // Doðacak küpün aktifliðini true yapmam gerek
            _Kupler[_AktifKupIndex].SetActive(true);
            // Bir sonraki küpün doðmasý için küpü artýrýyorum.
            _AktifKupIndex++;


            // Küp soketlerini küp arttýkça yukarý doðru çýkarmam gerekiyor.
            for (int i = 0; i < _kupSoketleri.Length; i++)
            {
                // Burada soketleri yukarý kaldýrdým. Bu yüzden y ekseninde .1f'lik bir artma oluyor.
                _kupSoketleri[i].transform.position = new Vector3(_kupSoketleri[i].transform.position.x,
                _kupSoketleri[i].transform.position.y + .1f, _kupSoketleri[i].transform.position.z);

                // Burada çarpýþtýrýcýlarý yukarý kaldýrýcam. Bu yüzden y ekseninde .1f'lik bir artma oluyor.
                _Carpistiricilar[i].transform.position = new Vector3(_Carpistiricilar[i].transform.position.x,
                _Carpistiricilar[i].transform.position.y + .1f, _Carpistiricilar[i].transform.position.z);
            }

            // Burada soketleri bi saðdan bi soldan çalýþacak þekilde yapýyorum.
            if(_AktifKupSoketIndex == 1)
            {
                _AktifKupSoketIndex = 0;
            }
            else
            {
                _AktifKupSoketIndex = 1;
            }
            _DokunmaAktif = true;
        }
    }

    public void ButonIslemleri(string ButonDeger)
    {
        switch (ButonDeger)
        {
            case "Durdur":
                Sesler[1].Play();
                PanelAc(2);
                Time.timeScale = 0;
                break;
            case "DevamEt":
                Sesler[1].Play();
                PanelKapat(2);
                Time.timeScale = 1;
                break;

            case "OyunaBasla":
                Sesler[1].Play();
                PanelKapat(1);
                PanelAc(0);
                YeniKupGelsin();
                break;
            case "Tekrar":
                Sesler[1].Play();
                SceneManager.LoadScene(_SahneIndex);
                Time.timeScale = 1;
                break;
            case "Cikis":
                Sesler[1].Play();
                PanelAc(4);
                break;
            case "Evet":
                Sesler[1].Play();
                Application.Quit();
                break;
            case "Hayir":
                Sesler[1].Play();
                PanelKapat(4);
                break;

            case "OyunSes":
                Sesler[1].Play();

                if (PlayerPrefs.GetInt("OyunSes") == 0)
                {
                    PlayerPrefs.SetInt("OyunSes", 1);
                    ButonGorselleri[0].sprite = SpriteObjeleri[0];
                    Sesler[0].mute = false;
                }
                else
                {
                    PlayerPrefs.SetInt("OyunSes", 0);
                    ButonGorselleri[0].sprite = SpriteObjeleri[1];
                    Sesler[0].mute = true;
                }
                break;

            case "EfektSes":
                Sesler[1].Play();

                if (PlayerPrefs.GetInt("EfektSes") == 0)
                {
                    PlayerPrefs.SetInt("EfektSes", 1);
                    ButonGorselleri[1].sprite = SpriteObjeleri[2];

                    for (int i = 1; i < Sesler.Length; i++)
                    {
                        Sesler[i].mute = false;
                    }
                }
                else
                {
                    PlayerPrefs.SetInt("EfektSes", 0);
                    ButonGorselleri[1].sprite = SpriteObjeleri[3];
                    for (int i = 1; i < Sesler.Length; i++)
                    {
                        Sesler[i].mute = true;
                    }
                }
                break;

        }

    }
    void SahneIlkIslemleri()
    {
        bestScoreText.text = PlayerPrefs.GetInt("BestScore").ToString();

        if (PlayerPrefs.GetInt("OyunSes") == 1)
        {
            ButonGorselleri[0].sprite = SpriteObjeleri[0];
            Sesler[0].mute = false;
        }
        else
        {
            ButonGorselleri[0].sprite = SpriteObjeleri[1];
            Sesler[0].mute = true;
        }


        if (PlayerPrefs.GetInt("EfektSes") == 1)
        {
            ButonGorselleri[1].sprite = SpriteObjeleri[2];

            for (int i = 1; i <Sesler.Length; i++)
            {
                Sesler[i].mute = false;
            }
        }
        else
        {
            ButonGorselleri[1].sprite = SpriteObjeleri[3];
            for (int i = 1; i < Sesler.Length; i++)
            {
                Sesler[i].mute = true;
            }
        }
    }
    void PanelAc(int Index)
    {
        Paneller[Index].SetActive(true);
    }
    void PanelKapat(int Index)
    {
        Paneller[Index].SetActive(false);
    }
}
