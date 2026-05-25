
using UnityEngine;
using UnityEngine.Tilemaps;

public class Ghost : MonoBehaviour
{
    public Tile tile;
    public Board board;
    public Piece trackingPiece;//the piece being replicated

    public Tilemap tileMap {get; private set;}

    public Vector3Int [] cells { get; private set; }//cells that compose the ghost piece
    public Vector3Int position { get; private set; }

    public bool isGhostPieceEnabled;

    private void Awake()
    {
        this.tileMap = GetComponentInChildren<Tilemap>();
        this.cells = new Vector3Int [4];
        //let's check if ghost piece is enabled or not based in preferences
        if(!PlayerPrefs.HasKey("ghostPieceEnabled"))
        {
            PlayerPrefs.SetInt("ghostPieceEnabled", 1);// 1 is true, 0 is false
        }
        int  ghostPiecePrefs = PlayerPrefs.GetInt("ghostPieceEnabled");
        if(ghostPiecePrefs == 0)
        {
            isGhostPieceEnabled = false;
        }
        else{
            isGhostPieceEnabled = true;
        }
    }

    private void LateUpdate()
    {
        Clear();
        if(this.board.IsGamePaused() == false && isGhostPieceEnabled == true)
        {
            //all the ghost piece functions will only happen if the game is not paused
            //this function will happen after our actual active piece updates, therefore lateUpdate
            Copy();
            Drop();
            Set();
        }

    }

    private void Clear()
    {
        for(int i = 0; i < this.cells.Length; i++)
        {
            Vector3Int tileposition = this.cells[i] + this.position;
            this.tileMap.SetTile(tileposition, null);
        }
    }

    private void Copy()
    {
        //copies the tiles from the tracking piece
        for(int i = 0; i < this.cells.Length; i++)
        {
            this.cells[i] = trackingPiece.cells[i];
        }
    }

    private void Drop()
    {
        Vector3Int position = trackingPiece.position;

        int currentRowOfTrackingPiece = position.y;
        int bottom = -this.board.boardSize.y / 2 - 1;//half the center position, that's why /2; the negative is to go to bottom

        this.board.Clear(trackingPiece);//clear the tracking piece while we discover the ghost piece place
        for (int row = currentRowOfTrackingPiece; row >= bottom; row--)//we'll track our rows until we reach bottom
        {
            position.y = row;
            if(this.board.IsValidPosition(this.trackingPiece, position))
            {
                //this is still a valid position in our board, so we get down one more row in our ghost piece
                this.position = position;
            }
            else{
                //this is not a valid position, so we reached bottom. stop. break the loop
                break;
            }

        }
        this.board.Set(trackingPiece);//brings back the tracking piece after discovering the ghost piece position
    }

    private void Set()
    {
        for(int i = 0; i < this.cells.Length; i++)
        {
            Vector3Int tileposition = this.cells[i] + this.position;
            this.tileMap.SetTile(tileposition, this.tile);
        }
    }

    public void EnableDisableGhostPiece(bool enable)
    {
        //Debug.Log("ghost piece changed enable. enabled=" + enable);
        this.isGhostPieceEnabled = enable;
    }


}
