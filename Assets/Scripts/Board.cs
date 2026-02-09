using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Board : MonoBehaviour
{

    public TetronimoData[] tetronimos;
    public TetrisManager tetrisManager;
    public Piece prefabPiece;
    public Tilemap tilemap;

    public Vector2Int boardSize;
    public Vector2Int startPosition;

    public float dropInterval = 0.5f;

    float dropTime = 0.0f;
    float thirdRound = 0;

    Dictionary<Vector3Int, Piece> pieces = new Dictionary<Vector3Int, Piece>();

    Piece activePiece;

    int left
    {
        get { return -boardSize.x / 2; }

    }
    int right
    {
        get { return boardSize.x / 2; }

    }
    int bottom
    {
        get { return -boardSize.y / 2; }

    }
    int top
    {
        get { return boardSize.y / 2; }

    }

    private void Update()
    {
        dropTime += Time.deltaTime;

        if (dropTime >= dropInterval)
        {
            dropTime = 0.0f;

            Clear(activePiece);
            bool moveResult = activePiece.Move(Vector2Int.down);
            Set(activePiece);

            // if the move fails, the piece is stuck so the placement ends
            if (!moveResult)
            {
                activePiece.freeze = true;
                CheckBoard();
                SpawnPiece();
            }
        }
    }

    public void SpawnPiece()
    {
        activePiece = Instantiate(prefabPiece);

        //The third round variable makes it so that every 3 piece dropped is
        //guarenteed to be my new piece
        if (thirdRound <= 3)
        {
            Tetronimo t = (Tetronimo)UnityEngine.Random.Range(0, tetronimos.Length);
            activePiece.Initialize(this, t);
            thirdRound++;
        }
        else
        {
            //Spawn my new piece and reset the piece counter to zero
            Tetronimo t = Tetronimo.P;
            activePiece.Initialize(this, t);
            thirdRound = 0;
        }

            CheckEndGame();

        Set(activePiece);
    }

    void CheckEndGame()
    {
        if (!IsPositionValid(activePiece, activePiece.position))
        {
            // if there is not a valid position for the newly placed piece
            // game over
            tetrisManager.SetGameOver(true);
        }
    }

    public void UpdateGameOver()
    {
        // gameOver being false means we either started a new game or reset the game
       if (!tetrisManager.gameOver)
        {
            ResetBoard();
        }
    }
    void ResetBoard()
    {
        // clear the gameObjects
        Piece[] foundPieces = FindObjectsByType<Piece>(FindObjectsSortMode.None);
        foreach (Piece piece in foundPieces) Destroy(piece.gameObject);

        activePiece = null;

        tilemap.ClearAllTiles();

        // clear dictionary
        pieces.Clear();

        SpawnPiece();
    }


    //remapping

    void SetTile(Vector3Int cellPosition,Piece piece)
    {
        if (piece == null)
        {
            tilemap.SetTile(cellPosition, null);
            
            pieces.Remove(cellPosition);

        }
        else
        {
            tilemap.SetTile(cellPosition, piece.data.tile);

            //this line is creating an association between the cell position and
            //the piece gameObject
            pieces[cellPosition] = piece;
        }
    }

    // Set will color the tiles for a piece

    public void Set(Piece piece)
    {
        for (int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int cellPosition = (Vector3Int)(piece.cells[i] + piece.position);
            SetTile(cellPosition, piece);
        }

    }
    public void Clear(Piece piece)
    {
        for (int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int cellPosition = (Vector3Int)(piece.cells[i] + piece.position);
            SetTile(cellPosition, null);
        }
    }
    public bool IsPositionValid(Piece piece, Vector2Int position)
    {
        for (int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int cellPosition = (Vector3Int)(piece.cells[i] + position);

            //bounds check
            if (cellPosition.x < left || cellPosition.x >= right ||
                cellPosition.y < bottom || cellPosition.y >= top) return false;

            //this checks if this position is occupied in the tile map
            if (tilemap.HasTile(cellPosition)) return false;
        }
        return true;
    }

    bool IsLineFull(int y)
    {
        for (int x = left; x < right; x++)
        {
            Vector3Int cellPosition = new Vector3Int(x, y);
            if (!tilemap.HasTile(cellPosition)) return false;
        }
        return true;
    }
    void DestroyLine(int y)
    {
        Debug.Log($"Destroy line: {y}");
        for (int x = left; x < right; x++)
        {
            Vector3Int cellPosition = new Vector3Int(x, y);

            if (pieces.ContainsKey(cellPosition))
            {
                Piece piece = pieces[cellPosition];

                piece.ReduceActiveCount();

                SetTile(cellPosition, null);
            }
        }
    }
    void ShiftRowsDown(int clearedRow)
    {
        for(int y = clearedRow + 1; y < top; y++)
        {
            Debug.Log($"Shift down {clearedRow + 1}");
            for (int x = left; x < right; x++)
            {
                Vector3Int cellPosition = new Vector3Int(x, y);

                if (pieces.ContainsKey(cellPosition))
                {
                    // Temporarily save the piece
                    Piece currentPiece = pieces[cellPosition];

                    // clear the tile
                    SetTile(cellPosition, null);

                    // move the tile down
                    cellPosition.y -= 1;
                    SetTile(cellPosition, currentPiece);
                }
            }
        }
    }
    public void CheckBoard()
    {
        List<int> destroyedLines = new List<int>();
        // scan from bottom to top
        for (int y = bottom; y < top; y++)
        {
            if (IsLineFull(y))
            {
                DestroyLine(y);
                destroyedLines.Add(y);
            }
        }

        Debug.Log(destroyedLines);

        int rowsShiftedDown = 0;
        foreach (int y in destroyedLines)
        {
            ShiftRowsDown(y - rowsShiftedDown);
            rowsShiftedDown++;
        }
        int score = tetrisManager.CalculateScore(destroyedLines.Count);

        tetrisManager.ChangeScore(score);
    }
}