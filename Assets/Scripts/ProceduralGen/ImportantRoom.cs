using UnityEngine;

public class ImportantRoom
{
    public RoomData roomData;
    public Vector2Int position;
    public ImportantRoom(RoomData rD, Vector2Int pos)
    {
        roomData = rD;
        position = pos;
    }
}
