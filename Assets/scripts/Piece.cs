using System.Diagnostics.Contracts;
using Unity.VisualScripting;
using System.Collections;
using UnityEngine;

public class Piece : MonoBehaviour
{
    public Board board {get; private set;} //this get and set is just so we don't need to create getters and setters manually
    public TetrominoData data { get; private set; }
    public Vector3Int [] cells { get; private set; }//cells that compose the piece
    public Vector3Int position { get; private set; }
    public int rotationIndex {get; private set; }//the index of rotation. it gets valoues 0,1,2,3 the four pos of rotation in tetris
    
    public float stepDelay = 0.5f;//delay of piece is by default 1s. if you want a higher difficulty, need to change this. the "f" is to change to a float
    public float lockDelay = 0.5f;//the delay before locking the pieces at the board. usually in tetris is 0.5s

    private float stepTime;
    private float lockTime; //every time we rotate a piece, it becomes 0. it's the time that passed to lock piece.

    private float fastDropTimer = 0f;
    private float fastDropInterval = 0.1f; // Adjust this value to control the speed of the fast drop

    private int chosenGameMode;


    public void Initialize(Board board, Vector3Int position, TetrominoData data, float StepDelayTime)
    {
        /*if(board == null)
        {
            Debug.Log("PIECE// ALERT! BOARD IS EMPTY");
        }
        else
        {
            Debug.Log("PIECE// board is okay");
        }*/
       this.board = board;
       this.position = position;
       this.data = data;
       this.rotationIndex = 0;
       this.stepTime = Time.time + StepDelayTime;
       this.lockTime = 0f;
       this.stepDelay = StepDelayTime;

       if(this.cells == null)
       {
            this.cells = new Vector3Int[data.cells.Length];
       }
       for(int i = 0; i < data.cells.Length; i++)
       {
            this.cells[i] = (Vector3Int) data.cells[i];
       }

        if (!PlayerPrefs.HasKey("difficultyLevel"))
        {
            PlayerPrefs.SetInt("difficultyLevel", 1);// 0 is easy, 1 is balanced, 2 is hard, 3 is practice
        }
        int difficultySelected = PlayerPrefs.GetInt("difficultyLevel");
        this.chosenGameMode = difficultySelected;
    }

   

    private void Update()
    {
        if(this.board != null && this.board.IsGamePaused() == false)
        {
            this.board.Clear(this);//erase the piece from the board, since it has moved
            this.lockTime += Time.deltaTime;//delta time is the last time passed since the last render of screen
            if(Input.GetKeyDown(KeyCode.Space) && this.board.GetDifficultyLevel() > 0 && this.chosenGameMode > 0)
            {
                this.HardDrop();
            }   
            else if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
               Move(Vector2Int.left);
            }
            else if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                Move(Vector2Int.right);
            }
            else if(Input.GetKey(KeyCode.DownArrow) && this.board.GetDifficultyLevel() > 0 && this.chosenGameMode > 0)//on easy mode you cannot speed up the pieces
            {
                fastDropTimer += Time.deltaTime;

                if (fastDropTimer >= fastDropInterval)
                {
                    Move(Vector2Int.down);
                    fastDropTimer = 0f;
                }

            }
            else if(Input.GetKeyDown(KeyCode.UpArrow))
            {
                this.Rotate(1);
                
            }
            else
            {
                fastDropTimer = 0f; // Reset the timer when the key is not held
            }

            if (Time.time >= stepTime)//time is greater than the limit we established for dropping pieces
            {
                //time to make a piece fall
             Step();
            }

            this.board.Set(this);//drawing the piece afer it has moved
            if(Input.GetKeyDown(KeyCode.C) && this.chosenGameMode == 1)//just in flow mode the hold piece is enabled
            {
                HoldMyPiece();
            }
        }
        
    }

    private void HoldMyPiece()
    {
        if(this.board.HasPlayerReachedHoldPieceLimit() == false)
        {
            this.board.Clear(this);
            this.board.HoldPiece();
        }
        
    }
    

    private void Step()
    {
        this.stepTime = Time.time + stepDelay; //current time + the fixed time of delay for our pieces to drop
                                                //we're pushing our time forward here
        Move(Vector2Int.down);//move piece downward;
        if(lockTime >= this.lockDelay)//if time has passed beyond the delay established for locking...
        {
            Lock();//lock the piece
        }
    }

    private void Lock ()
    {
        this.board.ResetNumTImesPlayerUsedHoldPiece();
        if(this.board.IsGamePaused() == false)
        {
             this.board.Set(this);
        }
        this.board.BlinkAndRemoveCompletedRows();//before I changed, this was the call for ClearLines method, that would only clear the lines, without blinking
        //now, before we spawn a new piece, we check if the player is close to losing or not, so we change BGM
        this.board.CheckIfPlayerIsCloseToGameOver();
        this.board.SpawnPiece();//spawn a new piece
    }

    private void HardDrop()
    {
        while(Move(Vector2Int.down))//while we try to move down...
        {
            continue;//if keeps entering the while loop
        }

        Lock();//hard drop instantly locks piece
    }
    private bool Move(Vector2Int translation)
    {
        Vector3Int newPosition = this.position;
        newPosition.x += translation.x;//this increments newposition with the x in translation
        newPosition.y += translation.y;
        bool validPosition = this.board.IsValidPosition(this, newPosition);
        if (validPosition)//same as validposition == true
        {
            this.lockTime = 0; //time passed to lock a piece gets reset. move is called when rotating too, in our test for wall kicks.
            this.position = newPosition;
        }
        return validPosition;
    }

    private void Rotate(int directionOfRotation)
    {
        int originalRotation = this.rotationIndex;
        this.rotationIndex = Wrap (this.rotationIndex + directionOfRotation, 0, 4);
            // wrap our rotation index so it only gets valid values 0, 1, 2 or 3.
        ApplyRotationMatrix(directionOfRotation);//apply the rotation without considering wall kicks

        if(!TestWallKicks(this.rotationIndex, directionOfRotation))
        {
            //if the wall kick test failed, we need to revert everything we did
            this.rotationIndex = originalRotation;
            ApplyRotationMatrix(-directionOfRotation); //rotate it back

        }

    }

    private void ApplyRotationMatrix(int directionOfRotation)
    {
        //this is the "simple" function for rotating pieces, without any wall kicks 
        for (int i = 0; i < this.cells.Length; i++)
        {
            Vector3 cell = this.cells[i];
            int x, y; 
            switch(this.data.tetromino)
            {
                case Tetromino.I://pieces I and O rotate differently
                case Tetromino.O:
                    cell.x -= 0.5f;
                    cell.y -= 0.5f;
                    x = Mathf.CeilToInt((cell.x * Data.RotationMatrix[0] * directionOfRotation) + (cell.y * Data.RotationMatrix[1] * directionOfRotation));
                    y = Mathf.CeilToInt((cell.x * Data.RotationMatrix[2] * directionOfRotation) + (cell.y * Data.RotationMatrix[3] * directionOfRotation));
                    break;
                default:
                    x = Mathf.RoundToInt((cell.x * Data.RotationMatrix[0] * directionOfRotation) + (cell.y * Data.RotationMatrix[1] * directionOfRotation));
                    y = Mathf.RoundToInt((cell.x * Data.RotationMatrix[2] * directionOfRotation) + (cell.y * Data.RotationMatrix[3] * directionOfRotation));
                    break;
            }

            this.cells[i] = new Vector3Int( x, y , 0);
        }
    }

    private bool TestWallKicks (int rotationIndex, int rotationDirection)
    {
        int wallKickIndex = GetWallKickIndex(rotationIndex, rotationDirection);
        for(int i = 0; i < this.data.wallKicks.GetLength(1); i++)
        {
            //checking to see if it's a valid wallKick
            Vector2Int translation = this.data.wallKicks[wallKickIndex, i];
            if(Move(translation))
            {
                //if the movement succeeds, then...
                return true;
            }
        }

        return false;
    }

    private int GetWallKickIndex(int rotationIndex, int rotationDirection)
    {
        int wallKickIndex = rotationIndex * 2;
        if(rotationDirection < 0)
        {
            wallKickIndex--;
        }

        return Wrap(wallKickIndex, 0, this.data.wallKicks.GetLength(0));

    }

    private int Wrap (int input, int min, int max)
    {
        //mathematical function to wrap our rotation index so it only gets values 0, 1, 2 or 3
            //if it goes beyond 3, goes back to 0. 
            //if it goes before 0, it goes back to 3
        if(input < min)
        {
            return max - (min - input) % (max - min);
        } else {
            return min + (input - min) % (max - min);
        }
    }

   
    

   

   

   
}
