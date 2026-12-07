using UnityEngine;

namespace BelowTheCity.AI
{
    [CreateAssetMenu(menuName = "Below The City/AI/Mender Profile", fileName = "SO_Mender")]
    public sealed class MenderProfile : ScriptableObject
    {
        [Header("Movement")]
        [Min(0f)] public float followSpeed = 3.6f;
        [Min(0f)] public float catchUpSpeed = 5.2f;
        [Min(0.5f)] public float followDistance = 2.8f;

        [Header("Work")]
        [Tooltip("Looks for faulty nodes within this distance of the PLAYER while following.")]
        [Min(1f)] public float assistRadius = 16f;

        [Header("Battery")]
        [Min(1f)] public float maxBattery = 100f;
        [Min(0f)] public float drainPerSecondFollow = 0.8f;
        [Min(0f)] public float drainPerSecondRepair = 4f;
        [Min(0f)] public float rechargePerSecond = 25f;
        [Range(0f, 100f)] public float lowBattery = 15f;

        [Header("Talk")]
        [TextArea] public string wakeLine = "SİSTEM… ÇEVRİMİÇİ. Bakım birimi M-7 hizmetinizde.";
        [TextArea] public string repairLine = "Arıza tespit edildi. Onarıma başlıyorum.";
        [TextArea] public string doneLine = "Hat stabil. Enerji akışı yeniden sağlandı.";
        [TextArea] public string lowBatteryLine = "Batarya kritik. Şarj istasyonuna gidiyorum.";
        [TextArea] public string waitLine = "Burada bekliyorum.";
    }
}
