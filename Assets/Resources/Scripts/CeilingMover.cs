using System.Collections;
using Meta.XR.MRUtilityKit;
using UnityEngine;

public class CeilingMover : MonoBehaviour
{
    [Tooltip("Speed at which the ceiling moves out")]
    [SerializeField] private float speed = 0.5f;

    [Tooltip("The EffectMesh spawning our ceiling")]
    [SerializeField] private EffectMesh ceilingEffectMesh;

    private void Start()
    {
        // mulai coroutine utama
        StartCoroutine(InitAndMove());
    }

    private IEnumerator InitAndMove()
    {
        // 1. Tunggu MRUK.Instance siap
        while (MRUK.Instance == null)
        {
            Debug.Log("MRUK.Instance == null, nunggu...");
            yield return null;
        }

        // 2. Tunggu sampai MRUK punya room
        MRUKRoom room = null;
        while (room == null)
        {
            if (MRUK.Instance.Rooms != null && MRUK.Instance.Rooms.Count > 0)
            {
                room = MRUK.Instance.GetCurrentRoom();
            }

            if (room == null)
            {
                Debug.Log("MRUK: belum ada room. Menunggu scene model dari device...");
                yield return null;
            }
        }

        Debug.Log($"MRUK: Room aktif = {room.name}, anchors = {room.Anchors.Count}");

        // 3. Pastikan ada CeilingAnchor
        if (!room.CeilingAnchor)
        {
            Debug.LogWarning("Room ini tidak punya CeilingAnchor!");
            yield break;
        }
        Debug.Log("EffectMesh null? " + (ceilingEffectMesh == null));
        Debug.Log("CeilingAnchor null? " + (room.CeilingAnchor == null));
        Debug.Log("Has key? " + (ceilingEffectMesh != null &&
                                 ceilingEffectMesh.EffectMeshObjects.ContainsKey(room.CeilingAnchor)));

        // 4. Tunggu EffectMesh spawn ceiling untuk anchor itu
        while (ceilingEffectMesh == null ||
               !ceilingEffectMesh.EffectMeshObjects.ContainsKey(room.CeilingAnchor))
        {
            Debug.Log("Hello world");

            // nunggu EffectMesh selesai bikin mesh
            yield return null;
        }

        // 5. Ambil wrapper & GameObject ceiling mesh
        var wrapper = ceilingEffectMesh.EffectMeshObjects[room.CeilingAnchor];
        var meshGo = wrapper.effectMeshGO;
        if (!meshGo)
        {
            Debug.LogError("No effectMeshGO found on wrapper!");
            yield break;
        }

        // 6. Lepas dari anchor supaya bebas digerakkan
        meshGo.transform.SetParent(null, true);

        // 7. Hitung jarak geser (setengah room + setengah mesh + margin)
        var roomBounds = room.GetRoomBounds();
        var meshBounds = meshGo.GetComponentInChildren<Renderer>().bounds;
        const float MARGIN = 0.1f;
        var distance = roomBounds.extents.x + meshBounds.extents.x + MARGIN;

        // 8. Geser ceiling pelan-pelan
        var moved = 0f;
        var dir = Vector3.right; // atau ganti arah sesuai kebutuhan
        while (moved < distance)
        {
            var step = speed * Time.deltaTime;
            meshGo.transform.Translate(dir * step, Space.World);
            moved += step;
            yield return null;
        }

        Debug.Log("Ceiling finished moving out.");
    }
}
