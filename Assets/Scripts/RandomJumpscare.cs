using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class RandomJumpscare : MonoBehaviour
{
    [Header("Propojení ve scénì")]
    public RawImage jumpscareDisplay;
    public AudioSource audioSource;

    [Header("Cesty uvnitø Assets/Resources")]
    public string imagesFolderPath = "Jumpscares/Images";
    public string soundsFolderPath = "Jumpscares/Sounds";

    [Header("Èasování a zvìtšení")]
    public float minTimeBetween = 25f;
    public float maxTimeBetween = 70f;
    public float scareDuration = 0.35f;   // Doba zvìtšování z 0 na cílovou velikost (poté hned zmizí)
    public float endScale = 1f;           // Cílová velikost (1 = plná velikost na obrazovce)

    private Texture2D[] loadedImages;
    private AudioClip[] pairedSounds;
    private AspectRatioFitter aspectFitter;
    private Coroutine scareCoroutine;

    void Start()
    {
        loadedImages = Resources.LoadAll<Texture2D>(imagesFolderPath);
        pairedSounds = new AudioClip[loadedImages.Length];

        int foundSoundsCount = 0;

        for (int i = 0; i < loadedImages.Length; i++)
        {
            string soundPath = $"{soundsFolderPath}/{loadedImages[i].name}";
            pairedSounds[i] = Resources.Load<AudioClip>(soundPath);

            if (pairedSounds[i] != null)
            {
                foundSoundsCount++;
            }
            else
            {
                Debug.LogWarning($"Jumpscare '{loadedImages[i].name}' nemá spárovaný zvuk v Resources/{soundPath}");
            }
        }

        Debug.Log($"Naèteno jumpscarù: {loadedImages.Length} (spárovaných zvukù: {foundSoundsCount})");

        if (jumpscareDisplay != null)
        {
            aspectFitter = jumpscareDisplay.GetComponent<AspectRatioFitter>();
            jumpscareDisplay.rectTransform.localScale = Vector3.zero;
            jumpscareDisplay.gameObject.SetActive(false);
        }

        StartCoroutine(JumpscareLoop());
    }

    IEnumerator JumpscareLoop()
    {
        while (true)
        {
            float waitTime = Random.Range(minTimeBetween, maxTimeBetween);
            yield return new WaitForSeconds(waitTime);

            TriggerJumpscare();
        }
    }

    [ContextMenu("Otestovat Jumpscare hned")]
    public void TriggerJumpscare()
    {
        if (jumpscareDisplay == null || loadedImages == null || loadedImages.Length == 0) return;

        int index = Random.Range(0, loadedImages.Length);
        Texture2D chosenImage = loadedImages[index];

        jumpscareDisplay.texture = chosenImage;

        if (aspectFitter != null && chosenImage.height > 0)
        {
            aspectFitter.aspectRatio = (float)chosenImage.width / chosenImage.height;
        }

        // Zaène na Scale (0, 0, 0) a zobrazí objekt
        jumpscareDisplay.rectTransform.localScale = Vector3.zero;
        jumpscareDisplay.gameObject.SetActive(true);

        if (audioSource != null && pairedSounds[index] != null)
        {
            audioSource.PlayOneShot(pairedSounds[index]);
        }

        if (scareCoroutine != null)
        {
            StopCoroutine(scareCoroutine);
        }
        scareCoroutine = StartCoroutine(ScaleUpAndHide());
    }

    IEnumerator ScaleUpAndHide()
    {
        float elapsed = 0f;
        Vector3 targetScale = Vector3.one * endScale;

        while (elapsed < scareDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / scareDuration);

            // Zrychlující pøiblížení smìrem ke kameøe
            float easedT = t * t;
            jumpscareDisplay.rectTransform.localScale = Vector3.Lerp(Vector3.zero, targetScale, easedT);

            yield return null;
        }

        // Po dosažení cílové velikosti jumpscare okamžitì skonèí
        jumpscareDisplay.rectTransform.localScale = Vector3.zero;
        jumpscareDisplay.gameObject.SetActive(false);
    }
}