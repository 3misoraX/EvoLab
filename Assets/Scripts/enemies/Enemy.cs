using System.Linq;
using UnityEngine;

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

    private void Start()
    {
        hp = maxHp;
        Position();
    }

    public void TakeDmg(int patk, int pmult = 1)
    {
        int dmg = Mathf.RoundToInt(((patk * pmult) / def * 0.7f * mult));
        hp -= Mathf.Abs(dmg);
    }

    private void Attack(UnitMovement u)
    {
        u.TakeDmg(atk);
    }

    public void Position()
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

    public void Turn()
    {
        Position();
        var focus = TileOnTop();
        //enemy movement logic
        //how to decide if an enemy attacks or not
        //maybe help its allies?
    }

    private RaycastHit2D? TileOnTop()
    {
        RaycastHit2D[] hits = Physics2D.RaycastAll(new Vector2(transform.position.x, transform.position.y), Vector2.zero);

        if(hits.Length > 0)
        {
            return hits.OrderByDescending(i => i.collider.transform.position.z).First();
        }

        return null;
    }
}
