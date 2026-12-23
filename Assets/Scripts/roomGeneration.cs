using Unity.VectorGraphics;
using UnityEngine;

public class roomGeneration : MonoBehaviour
{
    [Header("Room Amount")]
    bool[,] grid;
    Transform[,] roomNameGrid;
    [SerializeField] int maxRooms;
    [SerializeField] int minRooms;

    
    
    [Header("Room settings")]
    [SerializeField] Transform startRoom;
    [SerializeField] GameObject roomPrefab;

    GatewayActivate activateGate;

    [Header("Sphere prefab")]
    [SerializeField] GameObject winSphere;

    //rooms
    int randRoomAmount;
    int roomCount;

    //grid
    int currentRoomHeight;
    int currentRoomWidth;

    int gridWidth;
    int gridHeight;


    private void Start()
    {
        //grid dimensions are max room incase it wants to generate one straight line
        gridWidth = maxRooms *2 +1;
        gridHeight = maxRooms *2 +1;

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

            //setting pos and rotation as itd be unweildy to pass these directly into it
            Vector3 roomPosition = roomNameGrid[currentRoomHeight, currentRoomWidth].position;
            Quaternion roomRotation = roomNameGrid[currentRoomHeight, currentRoomWidth].rotation;

            do
            {
                //coordinating with the gate numbers i.e gate 1 is direction 1
                int direction = Random.Range(1, 5);

                switch (direction)
                {
                    case 1:
                        if (!grid[currentRoomHeight - 1, currentRoomWidth])
                        {
                            //activating gate 1 of current room
                            activateGate = roomNameGrid[currentRoomHeight, currentRoomWidth].GetComponent<GatewayActivate>();
                            activateGate.activate(1);

                            //making new room
                            roomPosition.x -= 50;
                            GameObject newRoom = Instantiate(roomPrefab, roomPosition, roomRotation);

                            //activating gate 4 of new room
                            activateGate = newRoom.GetComponent<GatewayActivate>();
                            activateGate.activate(3);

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
                            activateGate.activate(4);

                            roomNameGrid[currentRoomHeight, currentRoomWidth + 1] = newRoom.GetComponent<Transform>();
                            currentRoomWidth += 1;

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
                            activateGate.activate(1);

                            roomNameGrid[currentRoomHeight + 1, currentRoomWidth] = newRoom.GetComponent<Transform>();
                            currentRoomHeight += 1;

                            roomCount++;
                            complete = true;
                        }
                        break;

                    case 4:
                        if (!grid[currentRoomHeight, currentRoomWidth - 1])
                        {
                            //activating gate 4 of current room
                            activateGate = roomNameGrid[currentRoomHeight, currentRoomWidth].GetComponent<GatewayActivate>();
                            activateGate.activate(4);

                            roomPosition.z -= 50;
                            GameObject newRoom = Instantiate(roomPrefab, roomPosition, roomRotation);

                            //activating gate 1 of new room
                            activateGate = newRoom.GetComponent<GatewayActivate>();
                            activateGate.activate(2);

                            roomNameGrid[currentRoomHeight, currentRoomWidth - 1] = newRoom.GetComponent<Transform>();
                            currentRoomWidth -= 1;

                            roomCount++;
                            complete = true;
                        }
                        break;

                    default: break;

                }

                
            } while (!complete);

            //updates grid
            grid[currentRoomHeight, currentRoomWidth] = true;

            //checking if final room hgas been generated
            if (roomCount == randRoomAmount)
            {
                //generates sphere in the middle of final room
                Vector3 winSpherePos = roomNameGrid[currentRoomHeight, currentRoomWidth].position;
                winSpherePos.y -= 7f;

                Instantiate(winSphere, winSpherePos, roomNameGrid[currentRoomHeight, currentRoomWidth].rotation);
            }
        }
    }

}
