using System;
using UnityEngine;

public class RemovingState : IPlacementState
{
    private int gameObjectIndex = -1;
    Grid grid;
    PreviewSystem previewSystem;
    GridData floorData;
    GridData furnitureData;
    ObjectPlacer objectPlacer;

    public RemovingState(Grid grid, PreviewSystem previewSystem, GridData floorData, GridData furnitureData, ObjectPlacer objectPlacer)
    {
        this.grid = grid;
        this.previewSystem = previewSystem;
        this.floorData = floorData;
        this.furnitureData = furnitureData;
        this.objectPlacer = objectPlacer;

        previewSystem.StartShowingRemovePreview();
    }

    public void EndState()
    {
        previewSystem.StopShowingPreview();
    }

    public void OnAction(Vector3Int gridPosition)
    {
        GridData selectedData = null;
        if(furnitureData.CanPlaceObjectAt(gridPosition,Vector2Int.one) == false)
        {
            selectedData = furnitureData;
        }
        else if(floorData.CanPlaceObjectAt(gridPosition, Vector2Int.one) == false)
        {
            selectedData = floorData;
        }

        if(selectedData == null)
        {
            return;
        }
        else
        {
            gameObjectIndex = selectedData.GetRepresentationIndex(gridPosition);
            if(gameObjectIndex == -1)
                return;
            
            selectedData.RemoveObjectAt(gridPosition);
            objectPlacer.RemoveObjectAt(gameObjectIndex);
        }

        /*Vector3 cellCenter = grid.GetCellCenterWorld(gridPosition);

        Vector3 previewPosition = new Vector3(
            cellCenter.x,
            0,
            cellCenter.z
        );

        Vector3 cursorPosition = grid.CellToWorld(gridPosition);

        previewSystem.UpdatePosition(previewPosition, cursorPosition, CheckIfSelectionIsValid(gridPosition));*/

        Vector3 cellCenter = grid.GetCellCenterWorld(gridPosition);

        Vector3 cursorPosition = grid.CellToWorld(gridPosition);

        previewSystem.UpdatePosition(cellCenter, cursorPosition, CheckIfSelectionIsValid(gridPosition));
    }

    private bool CheckIfSelectionIsValid(Vector3Int gridPosition)
    {
        return !(furnitureData.CanPlaceObjectAt(gridPosition,Vector2Int.one) && floorData.CanPlaceObjectAt(gridPosition, Vector2Int.one));
    }

    public void UpdateState(Vector3Int gridPosition)
    {
        bool validity = CheckIfSelectionIsValid(gridPosition);

        Vector3 cellCenter = grid.GetCellCenterWorld(gridPosition);

        Vector3 previewPosition = new Vector3(
            cellCenter.x,
            0,
            cellCenter.z
        );

        Vector3 cursorPosition = grid.CellToWorld(gridPosition);

        previewSystem.UpdatePosition(previewPosition, cursorPosition, validity);
    }
}
