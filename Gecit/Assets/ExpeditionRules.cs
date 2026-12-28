using UnityEngine;
[CreateAssetMenu(menuName="Geçit/Sefer")]
public class ExpeditionRules:ScriptableObject{
 public float[] pressure={.63f,.82f,.91f,1,1.1f,.97f,1.19f,1.45f,.48f,1.1f};
 public float[] hearing={.76f,.88f,1.31f,1.1f,1.05f,.96f,1.15f,1.24f,.71f,1};
 public int[] north={80,153,227,302,422,614,719,821,947,1080};
 public string[] objectives={"İlk karşılaşmada dur ve gözlerini yana çevir","Yol ayrımında çömelerek ilerle","Telsizden kısa bir sinyal ver (4, E)","Dur ve yankıyı üç saniye dinle","İki yamacı dürbünle tara (1, sağ tuş)","Buzun üzerinden koşmadan geç","Haritayı açıp yolların birleştiği noktayı bul (3, E)","Kaya kemerinin altından geç","Buz geçidinde dört saniye sessiz kal","Kuzey sırtına ulaş"};
}
