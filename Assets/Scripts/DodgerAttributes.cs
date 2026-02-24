using UnityEngine;

public class DodgerAttributes 
{
    public int dodgerHealth;
    public int maxHealth;
    public int dodgerScore;
    public DodgerAttributes(int currdodgerHealth, int currmaxHealth, int currdodgerScore)
    {
        dodgerHealth = currdodgerHealth;
        maxHealth = currmaxHealth;
        dodgerScore = currdodgerScore;
    }

    public void setScore(int score)
    {
        dodgerScore = score;
    }

}