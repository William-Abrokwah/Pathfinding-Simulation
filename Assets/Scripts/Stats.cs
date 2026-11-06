using UnityEngine;

public static class Stats
{
    public static int pathRequests, pathFailures;
    public static int ordersPlaced, ordersDelivered, ordersCancelled;

    public static void Log(int n)
    {
        Debug.Log("n=" + n + " t=" + Time.time.ToString("F0") + "s | paths: " + pathRequests +
                  " (" + pathFailures + " failed) | orders: " + ordersPlaced + " placed, " +
                  ordersDelivered + " delivered, " + ordersCancelled + " cancelled");
    }
}