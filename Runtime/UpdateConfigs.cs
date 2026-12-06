using UnityEngine;

[CreateAssetMenu(fileName = "UpdateConfigs", menuName = "Configs/Update")]
public class UpdateConfigs : ScriptableObject
{
    public const string ResourceName = "UpdateConfigs";

    [SerializeField] private string minimumVersionKey = "minimum_version";
    [SerializeField, Min(1)] private float fetchTimeoutSeconds = 5;

    public string MinimumVersionKey => minimumVersionKey;
    public float FetchTimeoutSeconds => fetchTimeoutSeconds;
}
