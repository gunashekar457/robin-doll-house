using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class GhostController : MonoBehaviour
{
    public Transform player; // Reference to the player's transform
    public NavMeshAgent navMeshAgent;
    public Animator anim;
    public bool isHaunting = false;
    public GameObject cam1;
    
    public GameObject cam;
    public AudioSource scream;
    
    public float panelDisplayDelay = 3f;

    public float hauntSpeed = 3f; // Adjust this to control the ghost's speed while haunting

    private bool isCaught = false;
    private static readonly Vector3 CatchCameraEndPos = new Vector3(72.57f, 38.37f, 32.98f);

    public void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        if (anim != null)
            anim = anim.GetComponent<Animator>();

        if (cam != null)
            cam.SetActive(false);
    }

    public void Update()
    {
        if (isCaught) return;

        if (carry.Instance != null && carry.Instance.dollc != 0)
        {
            isHaunting = true;
        }

        if (isHaunting)
        {
            FollowPlayer();
        }
    }

    public void FollowPlayer()
    {
        if (player != null)
        {
            // Set the destination of the ghost to the player's position
            navMeshAgent.SetDestination(player.position);
            anim.Play("Scary Clown Walk");
        }
    }

    // Call this method to start the ghost's haunting behavior
    public void StartHaunting()
    {
        Debug.Log("i got called");
        isHaunting = true;
        navMeshAgent.speed = hauntSpeed;
    }

    // Call this method to stop the ghost's haunting behavior
    public void StopHaunting()
    {
        isHaunting = false;
        navMeshAgent.ResetPath();
        navMeshAgent.speed = 0f;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (isCaught || !other.gameObject.CompareTag("Player")) return;

        isCaught = true;
        isHaunting = false;

        if (navMeshAgent != null)
        {
            navMeshAgent.ResetPath();
            navMeshAgent.enabled = false;
        }

        // Position the ghost in front of the gameover camera animation (which ends at 72.57, 38.37, 32.98 facing +Z)
        Vector3 ghostPos = CatchCameraEndPos + Vector3.forward * 2.2f;
        transform.position = ghostPos;
        transform.rotation = Quaternion.LookRotation(Vector3.back);

        if (anim != null)
            anim.Play("Yelling Out");

        // Align the ghost's upper body / face with the camera height using its actual renderer bounds
        SkinnedMeshRenderer[] skinnedRenderers = GetComponentsInChildren<SkinnedMeshRenderer>(true);
        foreach (SkinnedMeshRenderer smr in skinnedRenderers)
        {
            smr.updateWhenOffscreen = true;
        }

        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
        if (renderers.Length > 0)
        {
            Bounds combinedBounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
            {
                combinedBounds.Encapsulate(renderers[i].bounds);
            }
            float faceY = combinedBounds.min.y + combinedBounds.size.y * 0.8f;
            float yOffset = CatchCameraEndPos.y - faceY;
            transform.position += new Vector3(0f, yOffset, 0f);
        }

        if (cam1 != null) cam1.SetActive(false);
        if (cam != null)
        {
            cam.SetActive(true);

            // Ensure there is a light on the jumpscare camera so the ghost is visible in HDRP
            Light catchLight = cam.GetComponentInChildren<Light>();
            if (catchLight == null)
            {
                GameObject lightObj = new GameObject("CatchLight");
                lightObj.transform.SetParent(cam.transform, false);
                catchLight = lightObj.AddComponent<Light>();
                catchLight.type = LightType.Point;
                catchLight.range = 10f;
                catchLight.intensity = 600f;
                catchLight.color = Color.white;
            }
        }
        if (scream != null) scream.Play();

        StartCoroutine(DisplayPanelAfterDelay());
    }
    private IEnumerator DisplayPanelAfterDelay()
    {
        
        yield return new WaitForSeconds(panelDisplayDelay);
        SceneManager.LoadScene("gameover");

    }
    }