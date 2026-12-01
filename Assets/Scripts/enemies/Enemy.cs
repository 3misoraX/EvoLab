using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using static Unity.Burst.Intrinsics.X86.Avx;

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
    public Animator anim;
    private EnemyManager manager;
    private TMP_Text tm;
    [Header("Audios")]
    public AudioClip hurtSound;
    public AudioClip deathSound;
    [SerializeField]
    private AudioSource source;

    private void Start()
    {
        tm = GetComponentInChildren<TMP_Text>();
        manager = GameObject.Find("enemyManager").GetComponent<EnemyManager>();
        hp = maxHp;
        tm.text = (hp + "/" + maxHp);
        pathFinder = new PathFinding();
        rangeFinder = new RangeFinder();
        Position();
        transform.position = new Vector3(transform.position.x, transform.position.y, 2);
        anim = GetComponent<Animator>();
        source = GetComponent<AudioSource>();
    }

    void LateUpdate()
    {
        //moving when active movement
        if (moving)
        {
            Move();
            //After moving checks if it reached its position
            if (!moving)
            {
                Map.Instance.ChangeLockedState(true);
                transform.position = new Vector3(transform.position.x, transform.position.y, 2);
                var unit = GetObjective();
                if(unit != null)
                {
                    Attack(unit);
                }
            }
        }
        
    }

    //get an ouchie :c
    public void TakeDmg(int patk, int pmult = 1)
    {
        int dmg = Mathf.RoundToInt(((patk * pmult) / def * 0.7f * mult));
        hp -= Mathf.Abs(dmg);
        tm.text = (hp + "/" + maxHp);
        if(hp <= 0)
        {
            source.clip = deathSound;
            source.Play();
            gameObject.SetActive(false);
        }
        else
        {
            source.clip = hurtSound;
            source.Play();
        }
    }

    //start enemy Turn
    public void Turn()
    {
        //Activating turn
        Map.Instance.ChangeLockedState(false);
        transform.position = new Vector3(transform.position.x, transform.position.y, 0);
        activeTurn = true;
        //positioning
        Position();
        //getting range and creating a path
        var focus = TileOnTop();
        inRange = rangeFinder.GetTilesInRange(activeTile, moveRange);
        PathToUnit();
        //Activating movement
        transform.position = new Vector3(transform.position.x, transform.position.y, 2);
        moving = true;
        this.anim.SetBool("Move", true);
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

    private void PathToUnit(OverlayTile target = null)
    {
        var unitList = GameObject.FindGameObjectsWithTag("Unit");
        float minDistance = 0.0f, distance;
        UnitMovement selectedUnit = null;
        foreach(var unit in unitList)
        {
            distance = Vector2.Distance(transform.position, unit.transform.position);
            if(minDistance == 0 || minDistance > distance)
            {
                minDistance = distance;
                selectedUnit = unit.GetComponent<UnitMovement>();
            }
        }
        //creating a path
        var p = pathFinder.Path(activeTile, selectedUnit.activeTile);
        p.Remove(selectedUnit.activeTile);
        for (int i = 0; i < p.Count; i++)
        {
            if (inRange.Contains(p[i]))
            {
                path.Add(p[i]);
            }
        }
        for(int i = 0; i < manager.activeEnemies.Count; i++)
        {
            for(int j = 0; j < path.Count; j++)
            {
                if (manager.activeEnemies[i].activeTile == path[j])
                {
                    path.RemoveAt(j);
                }

            }
        }
    }
    
    //moving towards the next tile
    private void Move()
    { 
        if(path.Count <= 0)
        {
            moving = false;
            this.anim.SetBool("Move", false);
            return;
        }
        var step = Time.deltaTime * 7;
        var Zindex = path[0].transform.position.z;
        transform.position = Vector2.MoveTowards(transform.position, path[0].transform.position, step);
        transform.position = new Vector3(transform.position.x, transform.position.y, Zindex);

        if (Vector2.Distance(transform.position, path[0].transform.position) < 0.0001f)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, 0);
            Position();
            transform.position = new Vector3(transform.position.x, transform.position.y, 2);
            path.RemoveAt(0);
        }
    }
    //attacking a unit
    private void Attack(UnitMovement u)
    {
        u.anim.SetTrigger("Hit");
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

    private UnitMovement? GetObjective()
    {
        var unitList = GameObject.FindGameObjectsWithTag("Unit");
        inRange = rangeFinder.GetTilesInRange(activeTile, atkRange);
        foreach(var unit in unitList)
        {
            foreach(var tile in inRange)
            {
                if(unit.GetComponent<UnitMovement>().activeTile == tile)
                {
                    return unit.GetComponent<UnitMovement>();
                }
            }
        }
        return null;
    }
}
