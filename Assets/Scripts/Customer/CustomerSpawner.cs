using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class CustomerSpawner : MonoBehaviour
{
    public Transform spawnPoint;
    public Transform exitPoint;
    public List<Table> tables = new List<Table>();
    public List<Customer> customerPrefabs = new List<Customer>();
    public float spawnInterval = 15f;
    public float spawnVariance = 5f;

    private float spawnTimer;
    private List<Customer> activeCustomers = new List<Customer>();

    private void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.isOpen) return;

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            SpawnCustomer();
            spawnTimer = spawnInterval + Random.Range(-spawnVariance, spawnVariance);
        }
    }

    private void SpawnCustomer()
    {
        Table freeTable = tables.Find(t => !t.isOccupied);
        if (freeTable == null) return;

        if (customerPrefabs.Count == 0) return;
        Customer prefab = customerPrefabs[Random.Range(0, customerPrefabs.Count)];

        Customer customer = Instantiate(prefab, spawnPoint.position, Quaternion.identity);
        activeCustomers.Add(customer);
        customer.EnterPub(spawnPoint, freeTable);
    }

    public void OpenBusiness()
    {
        GameManager.Instance.isOpen = true;
        spawnTimer = 2f;
    }

    public void CloseBusiness()
    {
        GameManager.Instance.isOpen = false;
        foreach (var customer in activeCustomers)
        {
            if (customer != null && customer.currentState != Customer.CustomerState.Exited)
            {
                customer.Leave(false);
            }
        }
    }
}
