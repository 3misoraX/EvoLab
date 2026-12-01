using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TMPro;

public class UnitMovement : MonoBehaviour
{
    [Header("Dependencies")]
    public OverlayTile activeTile;
    [HideInInspector]
    public Animator anim;
    public Unit form;
    [Header("Stats")]
    [HideInInspector]
    public int maxHp;
    private int hp;

    [HideInInspector]
    public int atk;

    [HideInInspector]
    public int def;
    [HideInInspector]
    public int movRange;
    [HideInInspector]
    public int atkRange;
    public int lvl = 1;
    public int xp = 0;
    public int mult = 1;
    [Header("Checks")]
    public bool acted = false;
    public bool attacked = false;
    private TMP_Text tmp;
    [Header("Form List")]
    public List<Unit> formlist = new List<Unit>();
    public AudioClip hurt;
    public AudioClip death;
    [SerializeField]
    private AudioSource source;

    void Start()
    {
        tmp = GetComponentInChildren<TMP_Text>();
        source = GetComponentInChildren<AudioSource>();
        maxHp = form.hp;
        hp = maxHp;
        atk = form.atk;
        def = form.def;
        movRange = form.movementRange;
        atkRange = form.actRange;
        anim = GetComponent<Animator>();
        tmp.text = (hp + "/" + maxHp);
    }

    public void Attack(Enemy e)
    {
        e.TakeDmg(atk);
    }

    public void TakeDmg(int eatk, int emult = 1)
    {
        int dmg = Mathf.RoundToInt(((eatk * emult) / def*0.7f*mult));
        hp -= Mathf.Abs(dmg);
        tmp.text = (hp + "/" + maxHp);
        if(hp <= 0)
        {
            gameObject.SetActive(false);
            source.clip = death;
            source.Play();
        }
        source.clip = hurt;
        source.Play();
    }

    public void Evolve()
    { 
        foreach(var evo in formlist)
        {
            if(lvl >= (evo.lvlToEvolve))
            {
                form = evo;
            }
        }
    }

    public IEnumerator GainExp(int exp)
    {
        xp += exp;
        while(xp >= (lvl * 10))
        {
            xp = Mathf.Abs(xp-(lvl*10));
            lvl++;
            yield return null;
        }
    }
}
