using System.Collections;
using UnityEngine.Tilemaps;
using UnityEngine;

public class BlinkingTile 
{
    public Tilemap tilemapOfTile {get; private set;}
    public TileBase blinkingTile {get; private set;}
    private Vector3Int positionOfBlinkingTile;
    public float blinkInterval = 0.2f;
    public int maxBlinkCount = 4;

    private int blinkCount = 0;

    public BlinkingTile(Tilemap tilemap, TileBase tileToBlink, Vector3Int position)
    {
        this.tilemapOfTile = tilemap;
        this.blinkingTile = tileToBlink;
        this.positionOfBlinkingTile = position;
    }

    public bool IsBlinkingFinished()
    {
        return blinkCount >= maxBlinkCount;
    } 



    public void StartBlinking()
    {
        BlinkManager.Instance.StartCoroutine(BlinkTile());
    }

    private IEnumerator BlinkTile()
    {
        while(blinkCount < maxBlinkCount)
        {
            tilemapOfTile.SetTile(positionOfBlinkingTile, null);//remove tile
            yield return new WaitForSeconds(blinkInterval);
            tilemapOfTile.SetTile(positionOfBlinkingTile, blinkingTile);//make tile appear again
            yield return new WaitForSeconds(blinkInterval);
            blinkCount++;
        }
    }

}
