public class TrackingProjectile : Porjectile
{
    [SerializeField] private float projectileSpeed = 1;
    [SerializeField] private float turnSpeed = 20;
    [SerializeField] private float detectionRange = 10;
    [SerializeField] private GameObject prefab;

}

public class RuntimeProjectile : MonoBehaviour {
    
    private Projectile data;
    public void private void Update() {
        data.ExecutionUpdate(this.gameObject);
    }
}