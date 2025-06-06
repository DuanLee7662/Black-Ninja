using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour
{
    protected float hp;
    protected int Coin = 0;
    protected string currentAnimName;
    [SerializeField] protected Animator anim;
    [SerializeField] protected HealthBar healthBar;
    [SerializeField] protected Combattext combattextPrefab;

    public bool IsDie => hp <= 0;

    private void Start()
    {
        OnInit();
    }

    protected void ChangeAnim(string animName)
    {
        if (currentAnimName != animName)
        {
            anim.ResetTrigger(animName);
            currentAnimName = animName;
            anim.SetTrigger(currentAnimName);
        }
    }

    //bắt đầu game với hp = 100
    public virtual void OnInit()
    {
        hp = 100;
        healthBar.OnInit(100, transform);
    }

    public virtual void OnDespawn()
    {
        
    }

    //hàm hồi máu
    public void addHP(float healAmount)
    {
        hp += healAmount;
        if (hp > 100)
        {
            hp = 100;
        }
        healthBar.SetNewHp(hp);
    }

    public void AddCoin(int amount)
{
    Coin += amount; // Cập nhật số coin trong nhân vật

    // Đảm bảo Game.Instance luôn được cập nhật
    if (Game.Instance != null)
    {
        Game.Instance.AddCoins(amount);
    }
    else
    {
        PlayerPrefs.SetInt("TempCoins", PlayerPrefs.GetInt("TempCoins", 0) + amount);
        PlayerPrefs.Save();
    }

    // Cập nhật UI
    UIManager.Instance.SetCoin(Game.Instance != null ? Game.Instance.totalCoins : Coin);
}



    //kiểm tra player chết
    protected virtual void OnDeath()
    {
        ChangeAnim("die");
        
        Invoke(nameof(OnDespawn), 2f);
    }

    public virtual void OnHit(float damage)
    {
        if (!IsDie)
        {
            hp -= damage;
            if (IsDie)
            {
                hp = 0;
                OnDeath();
            }

            healthBar.SetNewHp(hp);
            Instantiate(combattextPrefab, transform.position + Vector3.up, Quaternion.identity).OnInit(damage);
        }
    }

}

