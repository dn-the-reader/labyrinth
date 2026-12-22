using Unity.VectorGraphics;
using UnityEngine;

public class roomGeneration : MonoBehaviour
{
    [Header("Room Amount")]
    bool[,] grid;
    Transform[,] roomNameGrid;
    [SerializeField] int maxRooms;
    [SerializeField] int minRooms;

    [Header("Room Dimensions")]
    [SerializeField] float roomWidth;
    [SerializeField] float roomLength;

    [Header("Grid Dimensions")]
    [SerializeField] int gridWidth;
    [SerializeField] int gridHeight;

    [Header("Room settings")]
    [SerializeField] Transform startRoom;
    [SerializeField] GameObject roomPrefab;

    GatewayActivate activateGate;

    int randRoomAmount;
    int roomCount;

    int currentRoomHeight;
    int currentRoomWidth;


    private void Start()
    {
        roomCount = 0;
        randRoomAmount = Random.Range(minRooms, maxRooms);

        grid = new bool[gridHeight, gridWidth];
        roomNameGrid = new Transform[gridHeight, gridWidth];

        currentRoomHeight = gridHeight / 2;
        currentRoomWidth = gridWidth / 2;

        grid[currentRoomHeight, currentRoomWidth] = true;
        roomNameGrid[currentRoomHeight, currentRoomWidth] = startRoom;
    }


    private void FixedUpdate()
    {
        generate();
    }



    void generate()
    { 
        if (roomCount < randRoomAmount)
        {
     
            bool complete = false;
            Vector3 roomPosition = roomNameGrid[currentRoomHeight, currentRoomWidth].position;
            Quaternion roomRotation = roomNameGrid[currentRoomHeight, currentRoomWidth].rotation;

            do
            {
                //coordinating with the gate numbers i.e gate 1 is direction 1
                int direction = Random.Range(1, 4);

                switch (direction)
                {
                    case 1:
                        if (!grid[currentRoomHeight - 1, currentRoomWidth])
                        {
                            //activating gate 1 of current room
                            activateGate = roomNameGrid[currentRoomHeight, currentRoomWidth].GetComponent<GatewayActivate>();
                            activateGate.activate(4);

                            //making new room
                            roomPosition.x -= 50;
                            GameObject newRoom = Instantiate(roomPrefab, roomPosition, roomRotation);

                            //activating gate 4 of new room
                            activateGate = newRoom.GetComponent<GatewayActivate>();
                            activateGate.activate(4);

                            roomNameGrid[currentRoomHeight - 1, currentRoomWidth] = newRoom.GetComponent<Transform>();
                            currentRoomHeight -= 1;

                            roomCount++;
                            complete = true;
                        }
                        break;

                    case 2:
                        if (!grid[currentRoomHeight, currentRoomWidth + 1])
                        {
                            //activating gate 2 of current room
                            activateGate = roomNameGrid[currentRoomHeight, currentRoomWidth].GetComponent<GatewayActivate>();
                            activateGate.activate(2);

                            roomPosition.z += 50;
                            GameObject newRoom = Instantiate(roomPrefab, roomPosition, roomRotation);

                            //activating gate 3 of new room
                            activateGate = newRoom.GetComponent<GatewayActivate>();
                            activateGate.activate(3);

                            roomNameGrid[currentRoomHeight, currentRoomWidth + 1] = newRoom.GetComponent<Transform>();

                            roomCount++;
                            complete = true;
                        }
                        break;

                    case 3:
                        if (!grid[currentRoomHeight + 1, currentRoomWidth])
                        {
                            //activating gate 3 of current room
                            activateGate = roomNameGrid[currentRoomHeight, currentRoomWidth].GetComponent<GatewayActivate>();
                            activateGate.activate(3);

                            roomPosition.x += 50;
                            GameObject newRoom = Instantiate(roomPrefab, roomPosition, roomRotation);

                            //activating gate 2 of new room
                            activateGate = newRoom.GetComponent<GatewayActivate>();
                            activateGate.activate(2);

                            roomNameGrid[currentRoomHeight + 1, currentRoomWidth] = newRoom.GetComponent<Transform>();

                            roomCount++;
                            complete = true;
                        }
                        break;

                    case 4:
                        if (grid[currentRoomHeight, currentRoomWidth - 1])
                        {
                            //activating gate 4 of current room
                            activateGate = roomNameGrid[currentRoomHeight, currentRoomWidth].GetComponent<GatewayActivate>();
                            activateGate.activate(4);

                            roomPosition.z -= 50;
                            GameObject newRoom = Instantiate(roomPrefab, roomPosition, roomRotation);

                            //activating gate 1 of new room
                            activateGate = newRoom.GetComponent<GatewayActivate>();
                            activateGate.activate(1);

                            roomNameGrid[currentRoomHeight, currentRoomWidth - 1] = newRoom.GetComponent<Transform>();

                            roomCount++;
                            complete = true;
                        }
                        break;

                    default: break;



                }

            } while (!complete);

        }
    }

}
