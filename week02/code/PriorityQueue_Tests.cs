using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

[TestClass]
public class PriorityQueue_Tests
{
    [TestMethod]
    // Scenario: Enqueue two items with different priorities.
    // Expected Result: Dequeue should return the item with the higher priority.
    // Defect(s) Found: Highest priority item was not always selected correctly.
    public void TestDequeueHighestPriority()
    {
        var pq = new PriorityQueue();
        pq.Enqueue("low", 1);
        pq.Enqueue("high", 5);

        var result = pq.Dequeue();
        Assert.AreEqual("high", result);
    }

    [TestMethod]
    // Scenario: Enqueue multiple items with equal priority.
    // Expected Result: Dequeue should return the earliest item (FIFO order).
    // Defect(s) Found: Later items with equal priority were incorrectly chosen.
    public void TestFIFOEqualPriority()
    {
        var pq = new PriorityQueue();
        pq.Enqueue("first", 3);
        pq.Enqueue("second", 3);
        pq.Enqueue("third", 3);

        var result = pq.Dequeue();
        Assert.AreEqual("first", result);
    }

    [TestMethod]
    // Scenario: Enqueue several items with mixed priorities.
    // Expected Result: Dequeue should always remove the highest priority item,
    // and subsequent calls should continue until queue is empty.
    // Defect(s) Found: Items were not removed from the queue after being dequeued.
    public void TestMultipleDequeue()
    {
        var pq = new PriorityQueue();
        pq.Enqueue("A", 1);
        pq.Enqueue("B", 4);
        pq.Enqueue("C", 2);

        Assert.AreEqual("B", pq.Dequeue()); // highest priority
        Assert.AreEqual("C", pq.Dequeue()); // next highest
        Assert.AreEqual("A", pq.Dequeue()); // last remaining
    }

    [TestMethod]
    // Scenario: Attempt to dequeue from an empty queue.
    // Expected Result: InvalidOperationException with message "The queue is empty."
    // Defect(s) Found: Exception type or message did not match requirement.
    public void TestEmptyQueueThrows()
    {
        var pq = new PriorityQueue();

        try
        {
            pq.Dequeue();
            Assert.Fail("Exception should have been thrown.");
        }
        catch (InvalidOperationException e)
        {
            Assert.AreEqual("The queue is empty.", e.Message);
        }
        catch (Exception e)
        {
            Assert.Fail($"Unexpected exception type {e.GetType()} caught: {e.Message}");
        }
    }

    [TestMethod]
    // Scenario: Enqueue items with increasing priorities.
    // Expected Result: Dequeue should return items in descending priority order.
    // Defect(s) Found: Loop condition skipped last element, so highest priority at end was missed.
    public void TestPriorityOrderDescending()
    {
        var pq = new PriorityQueue();
        pq.Enqueue("X", 1);
        pq.Enqueue("Y", 2);
        pq.Enqueue("Z", 3);

        Assert.AreEqual("Z", pq.Dequeue()); // highest priority
        Assert.AreEqual("Y", pq.Dequeue()); // next
        Assert.AreEqual("X", pq.Dequeue()); // lowest
    }
}
