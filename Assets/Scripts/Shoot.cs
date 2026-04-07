using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class Shoot : MonoBehaviour
{
    public GameObject impactPrefab;
    public GameObject bloodPrefab;

    public int bullets;
    private bool isReloading;
    public float timeToRecharge;
    public float maxTimeToRecharge;

    public TextMeshProUGUI bulletCount;
    public Image ReloadProgress;
    public GameObject ReloadProgressBase;

    public AudioSource bang;
    public AudioSource reload;
    public AudioSource enemyOuch;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Fire1") && bullets > 0 && Time.timeScale == 1.0f)
        {
            PlayerShoot();
            Debug.Log(bullets);
            bang.PlayOneShot(bang.clip);
        }

        if (Input.GetButtonDown("Reload") && !isReloading){

            isReloading = true;
            reload.PlayOneShot(reload.clip);
        }


        if (isReloading)
        {
            ReloadProgressBase.SetActive(true);
            timeToRecharge += Time.deltaTime * 1;
            if (timeToRecharge >= maxTimeToRecharge)
            {

                Recharge();
            }
        }

        bulletCount.SetText("X" + bullets);
        UpdateReloadBar();

    }

    void PlayerShoot()
    {
        RaycastHit hit;

        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, 100f)) {

            

            Vector3 spawnPos = hit.point + ( hit.normal * 0.01f);

            Quaternion spawnRotation = Quaternion.LookRotation(hit.normal);

            if (hit.transform.CompareTag("Enemy"))
            {

                GameObject enemyImpact = Instantiate(bloodPrefab, spawnPos, spawnRotation);

                Destroy(enemyImpact, 1f);

                EnemyController enemy = hit.transform.GetComponentInParent<EnemyController>();

                if (enemy != null)
                {
                    enemy.TakeDamage(25f);
                    enemyOuch.PlayOneShot(enemyOuch.clip);
                }

            }
            else 
            {

                GameObject impact = Instantiate(impactPrefab, spawnPos, spawnRotation);

                Destroy(impact, 5f);
            }

            bullets -= 1;
        }


    }

   private void Recharge()
    {

            bullets = 10;
            timeToRecharge = 0;
            ReloadProgressBase.SetActive(false);
        isReloading = false;

    }

    private void UpdateReloadBar() 
    {
        ReloadProgress.fillAmount = timeToRecharge / maxTimeToRecharge;
    }

}
