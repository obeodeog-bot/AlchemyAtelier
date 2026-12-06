using UnityEngine;

public class GrindParticle : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("PotInside")) return;
        SFXManager.Instance.Play(SFXType.IngredientDropIntoPot);
        transform.SetParent(null);
        Destroy(gameObject, 0.3f);
        
    }
}
