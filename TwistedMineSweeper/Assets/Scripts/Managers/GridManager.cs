using System;
using System.Threading.Tasks;
using UnityEngine;
using Random = UnityEngine.Random;

public class GridManager : MonoBehaviour
{
    private Space[,] _grid;
    private Tuple<int, int>[] _bombsPositions;
    private const int _numberOfBombs = 10;
    private const int _gridSize = 9;

    private void Awake()
    {
        _grid = new Space[_gridSize, _gridSize];
        _bombsPositions = new Tuple<int, int>[_numberOfBombs];
    }

    private void OnEnable()
    {
        EventManager.Game.CheckConnectedEmptySpaces += CheckConnectedSpaces;
        EventManager.Game.InitGame += LoadBoard;
    }

    private void OnDisable()
    {
        EventManager.Game.CheckConnectedEmptySpaces -= CheckConnectedSpaces;
        EventManager.Game.InitGame -= LoadBoard;
    }

    private void CheckConnectedSpaces()
    {

    }

    private void LoadBoard()
    {
        // Place bombs randomly on the grid
        PlaceBombs();

        // Calculate the numbers for each space based on the bombs around them
        AssignSpaces();
    }

    private void PlaceBombs()
    {
        for(int i = 0; i < _numberOfBombs; i++)
        {
            int x = Random.Range(0, _gridSize);
            int y = Random.Range(0, _gridSize);
            Space space = _grid[x, y];
            _bombsPositions[i] = new Tuple<int, int>(x, y); // Store the bomb position to use to calculate the numbers right after placing the bombs

            if (space.GetType() == typeof(BombSpace))
            {
                i--;
                break;
            }

            _grid[x, y] = new BombSpace();
        }
    }

    private void AssignSpaces()
    {
        // Code refactoring: Have to assign methods here, so we'll go through each grid space, and check its neighbors, and if it is a bomb return to sum, if it is empty space, then just make it empty space.



        // Have to create 8 special cases for the corners and the edges of the grid. Then, loop through the rest of the bombs spaces and check every space around it, and, finally, calculate the numbers based on the bombs around them
        foreach(var bombPosition in _bombsPositions)
        {
            CheckNeighbors(bombPosition, _grid[bombPosition.Item1, bombPosition.Item2]);
        }
    }

    private void CheckEmptySpaces() // Receive info about the space clicked and use it on checkneighbors
    {
        //CheckNeighbors();
    }

    private void CheckNeighbors(Tuple<int, int> spacePosition, Space type)
    {
        switch (spacePosition)
        {
            case (0, 0): // Top left corner
                EnterTopLeftCorner(spacePosition, type);
                break;
            case (_gridSize-1, 0): // Top right corner
                EnterTopRightCorner(spacePosition, type);
                break;
            case (0, _gridSize - 1): // Bottom left corner
                EnterBottomLeftCorner(spacePosition, type);
                break;
            case (_gridSize-1, _gridSize-1): // Bottom right corner
                EnterBottomRightCorner(spacePosition, type);
                break;
            case (> 0, 0) and (< _gridSize-1, 0): // Top row means x is bigger than 0, so 1 minimum, and smaller than grid size - 1 = 8, so 7 maximum
                EnterTopRow(spacePosition, type);
                break;
            case (> 0, _gridSize-1) and (< _gridSize-1, _gridSize-1): // Bottom row
                EnterBottomRow(spacePosition, type);
                break;
            case (0, > 0) and (0, < _gridSize - 1): // Left column means y is bigger than 0, so 1 minimum, and smaller than grid size - 1 = 8, so 7 maximum
                EnterLeftRow(spacePosition, type);
                break;
            case (_gridSize-1, > 0) and (_gridSize-1, < _gridSize-1): // Right column
                    EnterRightRow(spacePosition, type);
                break;
            default:
                EnterDefaultCase(spacePosition, type);
                break;
        }
    }

    // Method to just enter the top left corner case, where we will then call the other methods to enter and check the spaces for either bombs or empty spaces depending on type
    private void EnterTopLeftCorner(Tuple<int, int> position, Space type)
    {
        EnterTopRow(new (position.Item1+1, position.Item2), type);
        EnterLeftRow(new (position.Item1, position.Item2+1), type);
        EnterDefaultCase(new (position.Item1+1, position.Item2+1), type);
    }

    private void EnterTopRightCorner(Tuple<int, int> position, Space type)
    {

    }

    private void EnterBottomLeftCorner(Tuple<int, int> position, Space type)
    {

    }

    private void EnterBottomRightCorner(Tuple<int, int> position, Space type)
    {

    }

    private void EnterTopRow(Tuple<int, int> position, Space type)
    {
        for (int y = 0; y < 2; y++) // goes through 2 rows
        {
            for (int x = -1; x < 2; x++) // goes through 3 columns
            {
                if (y == 0 && x == 0)
                    continue;
                else
                {
                    if (y == 0)
                        CheckTopRow(position, type);
                    else
                        CheckDefaultCase(position, type);
                }
            }
        }
    }

    private void EnterBottomRow(Tuple<int, int> position, Space type)
    {

    }

    private void EnterLeftRow(Tuple<int, int> position, Space type)
    {

    }

    private void EnterRightRow(Tuple<int, int> position, Space type)
    {

    }

    private void EnterDefaultCase(Tuple<int, int> position, Space type)
    {

    }

    // Method to check the top left corner case, where we will see if the spaces are bombs or empty depending on type
    private void CheckTopLeftCorner()
    {

    }

    private void CheckTopRightCorner(Tuple<int, int> position, Space type)
    {

    }

    private void CheckBottomLeftCorner(Tuple<int, int> position, Space type)
    {

    }

    private void CheckBottomRightCorner(Tuple<int, int> position, Space type)
    {

    }

    private void CheckTopRow(Tuple<int, int> position, Space type)
    {
        int numberOfBombsAround = 0;
        for (int y = 0; y < 2; y++) // goes through 2 rows
        {
            for (int x = -1; x < 2; x++) // goes through 3 columns
            {
                if (y == 0 && x == 0)
                {
                    continue;
                }
                else
                {
                    if (type.GetType() == typeof(BombSpace)) // if initial type is bomb space, we're calculating the number of bombs around the bomb space
                    {
                        if (_grid[position.Item1 + y, position.Item2 + x].GetType() == typeof(BombSpace))
                            numberOfBombsAround++; // Increase the number of bombs around the space by 1
                    }
                    /*else if (type.GetType() == typeof(EmptySpace))
                    {

                    }*/
                }
            }
        }

        if (type.GetType() == typeof(BombSpace))
        {
            _grid[position.Item1, position.Item2] = new NumberSpace();
            ((NumberSpace)_grid[position.Item1, position.Item2]).SetNumberOfBombsNearBy(numberOfBombsAround);
        }
        /*else if (type.GetType() == typeof(EmptySpace))
        {

        }*/
    }

    private void CheckBottomRow(Tuple<int, int> position, Space type)
    {

    }

    private void CheckLeftRow(Tuple<int, int> position, Space type)
    {

    }

    private void CheckRightRow(Tuple<int, int> position, Space type)
    {

    }

    private void CheckDefaultCase(Tuple<int, int> position, Space type)
    {

    }
}