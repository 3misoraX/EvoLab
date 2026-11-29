using System.Linq;
using UnityEngine;
using System.Collections.Generic;

public class Enemy : MonoBehaviour
{
    public OverlayTile activeTile;
    public int maxHp;
    [SerializeField]
    private int hp;
    public int moveRange;
    public int atkRange;
    public int def;
    public int atk;
    public int mult = 1;
    public int exp;
    private List<OverlayTile> inRange = new List<OverlayTile>();
    [SerializeField]
    private List<OverlayTile> path = new List<OverlayTile>();
    private PathFinding pathFinder;
    private RangeFinder rangeFinder;
    public bool moving = false;
    public bool activeTurn = false;

    private void Start()
    {
        hp = maxHp;
        pathFinder = new PathFinding();
        rangeFinder = new RangeFinder();
        Position();
        transform.position = new Vector3(transform.position.x, transform.position.y, 2);
    }

    void LateUpdate()
    {
        //moving when active movement
        if (moving)
        {
            Move();
            if (!moving)
            {
                activeTurn = false;
                transform.position = new Vector3(transform.position.x, transform.position.y, 0);
            }
        }
    }

    //get an ouchie :c
    public void TakeDmg(int patk, int pmult = 1)
    {
        int dmg = Mathf.RoundToInt(((patk * pmult) / def * 0.7f * mult));
        hp -= Mathf.Abs(dmg);
    }

    //start enemy Turn
    public void Turn()
    {
        transform.position = new Vector3(transform.position.x, transform.position.y, 0);
        activeTurn = true;
        Position();
        var focus = TileOnTop();
        inRange = rangeFinder.GetTilesInRange(activeTile, moveRange);
        PathToUnit();
        transform.position = new Vector3(transform.position.x, transform.position.y, 2);
        moving = true;
        //maybe help its allies?
    }

    //get standing tile
    private RaycastHit2D? TileOnTop()
    {
        RaycastHit2D[] hits = Physics2D.RaycastAll(new Vector2(transform.position.x, transform.position.y), Vector2.zero);

        if(hits.Length > 0)
        {
            return hits.OrderByDescending(i => i.collider.transform.position.z).First();
        }

        return null;
    }

    //bug: Returns a list with only 1 element, then 0
    private void PathToUnit(OverlayTile target = null)
    {
        //This first part must be the problem, probably its not detecting the objective
        var unitList = GameObject.FindGameObjectsWithTag("Unit");
        float minDistance = 0.0f, distance;
        UnitMovement selectedUnit = null;
        foreach(var unit in unitList)
        {
            distance = Vector2.Distance(transform.position, unit.transform.position);
            if(minDistance == 0 || minDistance < distance)
            {
                minDistance = distance;
                selectedUnit = unit.GetComponent<UnitMovement>();
            }
        }

        //creating a path
        path = pathFinder.Path(activeTile, selectedUnit.activeTile);
        Debug.Log(path.Count);
    }
    
    //moving towards the next tile
    private void Move()
    { 
        var step = Time.deltaTime * 7;
        var Zindex = path[0].transform.position.z;
        Debug.Log("Starting movement");
            transform.position = Vector2.MoveTowards(transform.position, path[0].transform.position, step);
            transform.position = new Vector3(transform.position.x, transform.position.y, Zindex);

        if (Vector2.Distance(transform.position, path[0].transform.position) < 0.0001f)
        {
            Position();
            path.RemoveAt(0);
        }
        if(path.Count <= 0)
        {
            moving = false;
        }
    }
    //attacking a unit
    private void Attack(UnitMovement u)
    {
        u.TakeDmg(atk);
    }

    //positioning the enemy on tile
    private void Position()
    {
        var focus = TileOnTop();
        if (focus.HasValue)
        {
            var tile = focus.Value.collider.gameObject.GetComponent<OverlayTile>();
            transform.position = tile.transform.position;
            GetComponent<SpriteRenderer>().sortingOrder = tile.GetComponent<SpriteRenderer>().sortingOrder + 1;
            activeTile = tile;
        }
    }
}
