using UnityEngine;

[CreateAssetMenu(fileName = "UpdateConfigs", menuName = "Configs/Update")]
public class UpdateConfigs : ScriptableObject
{
    public const string ResourceName = "UpdateConfigs";

    [SerializeField] private string minimumVersionKey = "minimum_version";
    [SerializeField, Min(1)] private float fetchTimeoutSeconds = 5;

    [SerializeField, Tooltip("Turn off when the game shows its own update popup: setup then adds no popup, art or texts.")]
    private bool usePackagePopUp = true;

    public string MinimumVersionKey => minimumVersionKey;
    public float FetchTimeoutSeconds => fetchTimeoutSeconds;
    public bool UsePackagePopUp => usePackagePopUp;
}
