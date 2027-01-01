public class Solution {
    public int LastStoneWeight(int[] stones) {
        var pq = new PriorityQueue<int, int>();
        foreach (int stone in stones)
            pq.Enqueue(stone, -stone);
        int s1 = 0, s2 = 0;
        while (pq.Count > 0)
        {
            s1 = pq.Dequeue();
            if (pq.Count == 0)
                return s1;
            s2 = pq.Dequeue();
            if (s1 > s2)
                pq.Enqueue(s1 - s2, -(s1 - s2));
            if (s2 > s1)
                pq.Enqueue(s2 - s1, -(s2 - s1));
        }
        if (pq.TryDequeue(out int solution, out _))
            return solution;
        else
            return 0;
    }
}
