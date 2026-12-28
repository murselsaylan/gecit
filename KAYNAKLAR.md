# Geçit • Çevre varlıkları

Poly Haven varlıkları [CC0 1.0](https://polyhaven.com/license) kapsamındadır. Unity ham dosyaları Assets/Resources/AlpineData klasöründen içe aktarır. İndirilen yedi dosyanın sağlama toplamları kaynağın dosya listesiyle doğrulandı.

| Kaynak | Kullanım | Yerel dosyalar |
|---|---|---|
| [Snow 02](https://polyhaven.com/a/snow_02) | 2K JPG, renk, OpenGL normal ve ortam gölgeleme | Firn_Base, Firn_Normal, Firn_Occlusion |
| [Rock Face 03](https://polyhaven.com/a/rock_face_03) | 2K JPG, renk, OpenGL normal ve ortam gölgeleme | Slate_Base, Slate_Normal, Slate_Occlusion |
| [Kloofendal 48d Partly Cloudy (Pure Sky)](https://polyhaven.com/a/kloofendal_48d_partly_cloudy_puresky) | 4096 × 2048 HDR gökyüzü | Clouds.hdr |

AlpineImport.cs yalnızca bu klasörün doku içe aktarma ayarlarını yönetir. PassTerrain.shader gökyüzünü ve yüzeyleri, Spindrift.shader yüzeyden savrulan ince kar tabakasını çizer. AlpineWorld.cs yerel temas gölgelerini ve döküntü taşlarını üretir.
