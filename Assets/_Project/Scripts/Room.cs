using System.Collections.Generic;
using UnityEngine;

public class Room : MonoBehaviour
{
    public enum Directions
    {TOP,RIGHT,BOTTOM,LEFT} // 4 directions of room
    [SerializeField] private GameObject topWall; // top wall 
    [SerializeField] private GameObject rightWall;  // right wall 
    [SerializeField] private GameObject bottomWall; // bottom wall 
    [SerializeField] private GameObject leftWall; // left wall 

    public Vector2Int Index { get; set; } // store room pos in maze using x y vals
    public bool visited = false; // track if this room has been visted during maze generation or not
    private Dictionary<Directions, GameObject> walls; // connect each direction with its wall gameobj
    private void Awake()
    {
        walls = new Dictionary<Directions, GameObject> // cretae a dcit to access walls usin direction
        {
            { Directions.TOP, topWall},{ Directions.RIGHT, rightWall},{Directions.BOTTOM, bottomWall },{Directions.LEFT, leftWall } // so this map each direction to its walll
        };
    }
    public void SetDirFlag(Directions direction, bool active) // active or deactive wall in given directin
    { walls[direction].SetActive(active);} // so we find wall using its direction and set it active or not
}