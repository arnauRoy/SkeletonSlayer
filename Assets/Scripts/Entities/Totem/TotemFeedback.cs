using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Entity))]
public class TotemFeedback : MonoBehaviour
{
    [Header("Visual Flash")]
    [SerializeField] private Renderer[] renderers;
    [SerializeField] private Color hitColor = Color.red;
    [SerializeField] private float flashDuration = 0.15f;

    [Header("Audio Alert")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip dieClip;
    [SerializeField] private float soundCooldown = 1.5f;
    private Entity totemEntity;
    private MaterialPropertyBlock propertyBlock;
    private Coroutine flashCoroutine;
    private float nextSoundTime;

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");



    private void Awake()
    {
        totemEntity = GetComponent<Entity>();
        propertyBlock = new MaterialPropertyBlock();

        if (renderers == null || renderers.Length == 0)
            renderers = GetComponentsInChildren<Renderer>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        if(totemEntity!=null){
            totemEntity.Damaged += OnTotemDamaged;
            totemEntity.Died+=OnTotemDead;
        }
    }

    private void OnDisable()
    {   
        if(totemEntity!=null){
            totemEntity.Damaged -= OnTotemDamaged;
            totemEntity.Died-=OnTotemDead;
        }

    }

    private void OnTotemDead(Entity e)
    {   
        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        ClearColor();
        if(dieClip!=null)audioSource.PlayOneShot(dieClip,0.3f);
    }
    private void OnTotemDamaged(Entity entity, Vector3 source)
    {    
      
        if (totemEntity.IsDead)return;

        // 1. Destello visual (reinicia si ya estaba parpadeando)
        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(FlashRoutine());

        // 2. Sonido de alerta con cooldown para no saturar si atacan varios a la vez
        if (audioSource != null && hitClip != null && Time.time >= nextSoundTime)
        {
            audioSource.PlayOneShot(hitClip);
            nextSoundTime = Time.time + soundCooldown;
        }
    }

    private IEnumerator FlashRoutine()
    {
        SetColor(hitColor);
        yield return new WaitForSeconds(flashDuration);
        ClearColor();
        flashCoroutine = null;
    }

    private void SetColor(Color color)
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null) continue;
            renderers[i].GetPropertyBlock(propertyBlock);
            propertyBlock.SetColor(BaseColorId, color); // URP / Lit
            propertyBlock.SetColor(ColorId, color);     // Built-in Standard
            renderers[i].SetPropertyBlock(propertyBlock);
        }
    }

    private void ClearColor()
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null) continue;
            renderers[i].SetPropertyBlock(null);
        }
    }
}