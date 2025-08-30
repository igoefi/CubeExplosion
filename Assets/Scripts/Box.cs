using System.Collections.Generic;
using UnityEngine;

public class Box : MonoBehaviour
{
    private static int MinCubeCount = 2;
    private static int MaxCubeCount = 6;

    [SerializeField] private bool _isFirstCube;
    private float _explodeChance = 1;

    [SerializeField] private Box _prefab;
    private MeshRenderer _meshRenderer;

    [Header("Explosion settings")]
    [SerializeField] float _spawnRadius;
    [SerializeField] float _explosionForce;

    private void Awake()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
    }

    public void OnClick()
    {
        SpawnAndExplode();
    }

    private void SpawnAndExplode()
    {
        var v = Random.value;
        if (v <= _explodeChance)
        {
            int count = Random.Range(MinCubeCount, MaxCubeCount + 1);

            for (int i = 0; i < count; i++)
            {
                Vector3 randomPos = transform.position + Random.insideUnitSphere * _spawnRadius;
                GameObject newBox = Instantiate(_prefab.gameObject, randomPos, Random.rotation, transform.parent);
                Rigidbody rb = newBox.GetComponent<Rigidbody>();
                newBox.transform.localScale = transform.localScale / 2;
                newBox.GetComponent<Box>().SetNewBox(_explodeChance);
                rb.AddExplosionForce(_explosionForce, transform.position, _spawnRadius * 2f, 0.7f, ForceMode.Impulse);
            }
        }

        Destroy(gameObject);
    }

    public void SetNewBox(float parentChance)
    {
        _explodeChance = parentChance / 2;
        SetRandomColor();
    }

    private void SetRandomColor()
    {
        _meshRenderer.material.color = Random.ColorHSV();
    }
}
