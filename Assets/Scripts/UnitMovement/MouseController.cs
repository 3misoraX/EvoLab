using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using static Arrows;

public class MouseController : MonoBehaviour
{
    public float speed = 2;
    public int range = 3;

    public GameObject unitPrefab;
    [SerializeField]
    private UnitMovement unit;
    [SerializeField]
    private List<GameObject> activeUnits = new List<GameObject>();

    private PathFinding pathFinder;
    private RangeFinder rangeFinder;
    private Arrows translator;
    public List<OverlayTile> path = new List<OverlayTile>();
    public List<OverlayTile> inRange = new List<OverlayTile>();
    [SerializeField]
    private bool moving = false;
    public bool activeTurn = false;

    void Start()
    {
        pathFinder = new PathFinding();
        rangeFinder = new RangeFinder();
        translator = new Arrows();
        activeUnits.AddRange(GameObject.FindGameObjectsWithTag("Unit"));
        activeTurn = true;
    }

    private IEnumerator CheckTurn()
    {
        int usedUnits = 0;
        foreach(var u in activeUnits)
        {
            if (u.GetComponent<UnitMovement>().acted && u.GetComponent<UnitMovement>().attacked)
            {
                usedUnits++;
            }
            yield return null;
        }
        if(usedUnits >= activeUnits.Count)
        {
            activeTurn = false;
        }
    }

    public void EndTurn()
    {
        foreach(var u in activeUnits)
        {
            if (!u.activeInHierarchy)
            {
                activeUnits.Remove(u);
                Destroy(u.gameObject);
            }
            u.GetComponent<UnitMovement>().acted = true;
            u.GetComponent<UnitMovement>().attacked = true;
        }
        StartCoroutine(CheckTurn());
    }

    public void PlayerTurn()
    {
        GetComponent<AudioSource>().Play();
        foreach(var u in activeUnits)
        {
            u.GetComponent<UnitMovement>().acted = false;
            u.GetComponent<UnitMovement>().attacked = false;
        }
        activeTurn = true;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        //cursor control
        var focusTile = GetFocusTile();

        //get whatever is on the tile
        if (focusTile.HasValue)
        {
            GameObject overlay = focusTile.Value.collider.gameObject;
            transform.position = overlay.transform.position;
            gameObject.GetComponent<SpriteRenderer>().sortingOrder = overlay.GetComponent<SpriteRenderer>().sortingOrder;

            //creating a path for the unit to the cursor position
            if (inRange.Contains(overlay.GetComponent<OverlayTile>()) && !moving && unit != null)
            {
                path = pathFinder.Path(unit.activeTile, overlay.GetComponent<OverlayTile>());

                //arrow displaying
                foreach(var tile in inRange)
                {
                    tile.DisplayArrow(ArrowDirection.None);
                }

                for(int i = 0; i < path.Count; i++)
                {
                    var previous = i > 0 ? path[i - 1] : unit.activeTile;
                    var next = i < path.Count - 1 ? path[i + 1] : null;
                    ArrowDirection dir = translator.Translate(path[i], previous, next);
                    path[i].DisplayArrow(dir);
                }
            }

            if(Mouse.current.leftButton.wasPressedThisFrame && activeTurn)
            {
                //moving
                if (unit == null && focusTile.Value.collider.gameObject.tag == "Unit")
                {
                    //getting a unit
                    unit = focusTile.Value.collider.gameObject.TryGetComponent<UnitMovement>(out UnitMovement u)? u : null;
                    //selecting a unit
                    if(unit != null && (unit.acted && unit.attacked) == false)
                    {
                        unit.transform.position = new Vector3(unit.transform.position.x, unit.transform.position.y, 0);
                        focusTile = GetFocusTile();
                        overlay = focusTile.Value.collider.gameObject;
                        PositionUnit(overlay.GetComponent<OverlayTile>());
                        GetTilesInRange();
                    }
                }
                //making a unit attack
                else if(unit != null && focusTile.Value.collider.gameObject.tag == "Enemy" && !unit.attacked)
                {
                    //getting the enemy
                    var enemy = focusTile.Value.collider.gameObject.GetComponent<Enemy>();
                    enemy.transform.position = new Vector3(enemy.transform.position.x, enemy.transform.position.y, 0);
                    focusTile = GetFocusTile();
                    overlay = focusTile.Value.collider.gameObject;
                    if (overlay.GetComponent<OverlayTile>().InAttackRange && overlay.GetComponent<OverlayTile>().blocked == false)
                    {
                        foreach (var tile in inRange)
                        {
                            tile.Hide();
                            tile.blocked = true;
                        }
                        unit.Attack(enemy);
                        enemy.anim.SetTrigger("Hit");
                        unit.attacked = true;
                        unit.transform.position = new Vector3(unit.transform.position.x, unit.transform.position.y, 2);
                        enemy.transform.position = new Vector3(enemy.transform.position.x, enemy.transform.position.y, 2);
                        unit = null;
                    }
                    else
                    {
                        enemy.transform.position = new Vector3(enemy.transform.position.x, enemy.transform.position.y, 2);
                    }
                    StartCoroutine(CheckTurn());
                }
                //making the unit move
                else if(unit != null && overlay.GetComponent<OverlayTile>().blocked == false && !unit.acted)
                {
                    foreach (var tile in inRange)
                    {
                        tile.Hide();
                        tile.blocked = true;
                    }
                    moving = true;
                    unit.anim.SetBool("Move", true);
                }
            }

            if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                unit = null;

                foreach (var tile in inRange)
                {
                    tile.Hide();
                    tile.blocked = true;
                }
            }
        }
        //Actually moving
        if(path.Count > 0 && moving)
        {
            MoveUnit();
        }

        if(activeUnits.Count == 0)
        {
           SceneManager.LoadScene("Menu");
        }
    }

    //moving function
    public void MoveUnit()
    {
        var step = speed * Time.deltaTime;
        var zIndex = path[0].transform.position.z;

        unit.transform.position = Vector2.MoveTowards(unit.transform.position, path[0].transform.position, step);
        unit.transform.position = new Vector3(unit.transform.position.x, unit.transform.position.y, zIndex);

        if(Vector2.Distance(unit.transform.position, path[0].transform.position) < 0.0001f)
        {
            PositionUnit(path[0]);
            path.RemoveAt(0);
        }

        if(path.Count == 0)
        {
            moving = false;
            unit.transform.position = new Vector3(unit.transform.position.x, unit.transform.position.y, 2);
            unit.acted = true;
            unit.anim.SetBool("Move", false);
            unit = null;
            StartCoroutine(CheckTurn());
        }
    }

    //cursor control function
    public RaycastHit2D? GetFocusTile()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 mousePos2d = new Vector2(mousePos.x, mousePos.y);
        RaycastHit2D[] hits = Physics2D.RaycastAll(mousePos2d, Vector2.zero);

        if(hits.Length > 0)
        {
            return hits.OrderByDescending(i => i.collider.transform.position.z).First();
        }

        return null;
    }

    //center unit in the tile
    public void PositionUnit(OverlayTile tile)
    {
        unit.transform.position = tile.transform.position;
        unit.gameObject.GetComponent<SpriteRenderer>().sortingOrder = tile.GetComponent<SpriteRenderer>().sortingOrder+1;
        unit.activeTile = tile;
    }

    //get the range of action of a unit
    private void GetTilesInRange()
    {
        if (!unit.acted)
        {
            inRange = rangeFinder.GetTilesInRange(unit.activeTile, unit.movRange);
            foreach(var tile in inRange)
            {
                tile.Show();
                tile.blocked = false;
            }
        }
        else if(unit.acted && !unit.attacked)
        {
            inRange = rangeFinder.GetTilesInRange(unit.activeTile, unit.atkRange);
        }

        if (!unit.attacked)
        {
            foreach(var tile in rangeFinder.GetTilesInRange(unit.activeTile, unit.atkRange))
            {
                tile.ShowAttack();
                tile.blocked = false;
            }
        }

    }
}
