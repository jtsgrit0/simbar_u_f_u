using System;
using System.Collections.Generic;
using UnityEngine;

public class OrderManager : MonoBehaviour
{
    public List<DrinkData> availableDrinks = new List<DrinkData>();
    public float orderDecisionTime = 3f;

    private Dictionary<Customer, float> customerTimers = new Dictionary<Customer, float>();

    private void Update()
    {
        List<Customer> keys = new List<Customer>(customerTimers.Keys);
        foreach (var customer in keys)
        {
            if (customer == null || customer.desiredDrink != null)
            {
                customerTimers.Remove(customer);
                continue;
            }

            if (customer.currentState == Customer.CustomerState.Waiting)
            {
                customerTimers[customer] += Time.deltaTime;
                if (customerTimers[customer] >= orderDecisionTime)
                {
                    DrinkData randomDrink = availableDrinks[UnityEngine.Random.Range(0, availableDrinks.Count)];
                    customer.PlaceOrder(randomDrink);
                    GameManager.Instance.activeOrders.Add(new Order(customer, randomDrink));
                    customerTimers.Remove(customer);
                }
            }
        }
    }

    public void RegisterCustomer(Customer customer)
    {
        if (!customerTimers.ContainsKey(customer))
        {
            customerTimers.Add(customer, 0f);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, 1f);
    }
}
