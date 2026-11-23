using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BreakoutManager : MonoBehaviour
{
    public int count = 10;
    //I use a static variable to make this accessible from anywhere
    //You can access this variable from anywhere by typing 'BreakoutManager.Me'
    //No need to capture the BreakoutManager in a variable name first, like you usually need
    public static BreakoutManager Me;
    //As a manager, I keep a link to all the major game elements
    public PaddleController Paddle;
    public BallController Ball;
    
    //The brick prefab
    public BrickController BrickPrefab;
    
    //I keep a list of all bricks that exist
    public List<BrickController> AllBricks;

    [ Header("brick array vars")]
    public Vector2 brickArrayBounds = Vector2.one;
    public Vector2 brickArrayPadding = Vector2.zero;
    public Transform leftWall, rightWall, topWall;

    void Start()
    {

        //I need to register myself as 'the' BreakoutManager
        BreakoutManager.Me = this;

        float xLength = leftWall.position.x - rightWall.position.x;
        xLength -= leftWall.localScale.x;
        //find the scale of the brickPrefab
        float xScale = BrickPrefab.transform.localScale.x;
        float yScale = BrickPrefab.transform.localScale.y;

        //first we're just finding the # bricks that fits into the xLength by dividing xLength by xScale
        //Then using a rounding function (Mathf.Floor) to find the nearest int that is less then (xLength/xScale)
        //finally casting to an int using (int) shorthand
        int xCount = (int)Mathf.Floor(xLength / xScale);
        for (int i = 0; i < brickArrayBounds.x; i++)
        {
            for (int j = 0; j < brickArrayBounds.y; j++)
            {
                //int xCount = (int)Mathf.Floor(xLength / xScale);
                float xPos = (i * xScale) + (i * brickArrayPadding.x);
                float yPos = (j * yScale) + (j * brickArrayPadding.y);
                BrickController b = Instantiate(BrickPrefab, new Vector3(xPos, yPos, 0), Quaternion.identity);
            }

        }

        void Update()
        {
            //Check to see if all the bricks have been broken
            if (AllBricks.Count == 0)
            {
                //If so, win
                SceneManager.LoadScene("You Win");
            }
        }
    }  
}
