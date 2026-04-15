using TMPro;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private bool hasPackage = false;
    private bool hasPackage1 = false;
    private bool hasPackage2 = false;
    private bool hasPackage3 = false;

    public TextMeshProUGUI deliveryCounter;
    public TextMeshProUGUI firstPackageText;
    public TextMeshProUGUI secondPackageText;
    public TextMeshProUGUI thirdPackageText;
    public TextMeshProUGUI finishDeliveries;

    public AudioClip hitSound;
    public AudioClip dropOffSound;
    public AudioClip pickUpSound;
    public AudioClip errorSound;

    private AudioSource _playerAudio;

    private int _deliveryCounter = 0;

    private Rigidbody _rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _playerAudio = GetComponent<AudioSource>();
        deliveryCounter.text = "Successful Deliveries: " + _deliveryCounter;
        firstPackageText.text = "No packages held";
        secondPackageText.gameObject.SetActive(false);
        thirdPackageText.gameObject.SetActive(false);
        finishDeliveries.color = Color.red;
        finishDeliveries.gameObject.SetActive(false);

    }

    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.W))
        {
            _rb.AddForce(Vector3.forward * 10);
        }

        if (Input.GetKey(KeyCode.A))
        {
            _rb.AddForce(Vector3.left * 10);
        }

        if (Input.GetKey(KeyCode.S))
        {
            _rb.AddForce(Vector3.back * 10);
        }

        if (Input.GetKey(KeyCode.D))
        {
            _rb.AddForce(Vector3.right * 10);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!hasPackage)
        {
            if (other.CompareTag("Pickup"))
            {
                _playerAudio.PlayOneShot(pickUpSound);
                hasPackage = true;

                int num1 = Random.Range(0, 3);
                int num2 = Random.Range(0, 3);
                
                firstPackageText.gameObject.SetActive(false);
                secondPackageText.gameObject.SetActive(false);
                thirdPackageText.gameObject.SetActive(false);

                while (num1 == num2)
                {
                    num2 = Random.Range(0, 3);
                }

                if (num1 == 0 || num2 == 0)
                {
                    hasPackage1 = true;
                    Debug.Log("picked up 1");
                    firstPackageText.text = "Package for A";
                    firstPackageText.gameObject.SetActive(true);
                }

                if (num1 == 1 || num2 == 1)
                {
                    hasPackage2 = true;
                    Debug.Log("picked up 2");
                    secondPackageText.text = "Package for B";
                    secondPackageText.gameObject.SetActive(true);
                }

                if (num1 == 2 || num2 == 2)
                {
                    hasPackage3 = true;
                    thirdPackageText.text = "Package for C";
                    thirdPackageText.gameObject.SetActive(true);
                    Debug.Log("picked up 3");
                }
            }

            if (other.CompareTag("Dropoff1"))
            {
                finishDeliveries.gameObject.SetActive(true);
                finishDeliveries.text = "YOU DO NOT HAVE A PACKAGE FOR 'A'";
                _playerAudio.PlayOneShot(errorSound);
            }
            if (other.CompareTag("Dropoff2"))
            {
                finishDeliveries.gameObject.SetActive(true);
                finishDeliveries.text = "YOU DO NOT HAVE A PACKAGE FOR 'B'";
                _playerAudio.PlayOneShot(errorSound);

            }
            if (other.CompareTag("Dropoff3"))
            {
                finishDeliveries.gameObject.SetActive(true);
                finishDeliveries.text = "YOU DO NOT HAVE A PACKAGE FOR 'C'";
                _playerAudio.PlayOneShot(errorSound);

            }
            

        }
        else if (hasPackage)
        {
            if (other.CompareTag("Dropoff1"))
            {
                if (hasPackage1)
                {
                    hasPackage1 = false;
                    Debug.Log("Dropped off 1");
                    _deliveryCounter++;
                    deliveryCounter.text = "Successful Deliveries: " + _deliveryCounter;
                    firstPackageText.gameObject.SetActive(false);
                    _playerAudio.PlayOneShot(dropOffSound);

                }
                else
                {
                    finishDeliveries.gameObject.SetActive(true);
                    finishDeliveries.text = "YOU DO NOT HAVE A PACKAGE FOR 'A'";
                    _playerAudio.PlayOneShot(errorSound);

                }
            }

            if (other.CompareTag("Dropoff2"))
            {
                if (hasPackage2)
                {
                    hasPackage2 = false;
                    Debug.Log("Dropped off 2");
                    _deliveryCounter++;
                    deliveryCounter.text = "Successful Deliveries: " + _deliveryCounter;
                    secondPackageText.gameObject.SetActive(false);
                    _playerAudio.PlayOneShot(dropOffSound);

                }
                else
                {
                    finishDeliveries.gameObject.SetActive(true);
                    finishDeliveries.text = "YOU DO NOT HAVE A PACKAGE FOR 'B'";
                    _playerAudio.PlayOneShot(errorSound);

                }
            }

            if (other.CompareTag("Dropoff3"))
            {
                if (hasPackage3)
                {
                    hasPackage3 = false;
                    Debug.Log("Dropped off 3");
                    _deliveryCounter++;
                    deliveryCounter.text = "Successful Deliveries: " + _deliveryCounter;
                    _playerAudio.PlayOneShot(dropOffSound);
                    thirdPackageText.gameObject.SetActive(false);
                }
                else
                {
                    finishDeliveries.gameObject.SetActive(true);
                    finishDeliveries.text = "YOU DO NOT HAVE A PACKAGE FOR 'C'";
                    _playerAudio.PlayOneShot(errorSound);

                }
            }

            if (other.CompareTag("Pickup"))
            {
                finishDeliveries.gameObject.SetActive(true);
                finishDeliveries.text = "FINISH YOUR CURRENT DELIVERIES FIRST";
                _playerAudio.PlayOneShot(errorSound);

            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Pickup") | other.CompareTag("Dropoff1") | other.CompareTag("Dropoff2") |
            other.CompareTag("Dropoff3"))
        {
            finishDeliveries.gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (hasPackage1 | hasPackage2 | hasPackage3)
        {
            hasPackage = true;
        }
        else
        {
            hasPackage = false;
            firstPackageText.text = "No packages held";
            firstPackageText.gameObject.SetActive(true);

        }
    }
}