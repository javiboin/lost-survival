using UnityEngine;

public class EnemySettings : MonoBehaviour
{
    [SerializeField] private Color _playerColor = Color.darkRed;
    private MeshRenderer _meshRenderer;

    void Awake()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
        _meshRenderer.material.color = _playerColor;
    }
}
