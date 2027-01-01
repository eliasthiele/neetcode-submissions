public class KthLargest {

    int _k;
    PriorityQueue<int, int> _pq;

    public KthLargest(int k, int[] nums) {
        _k = k;
        _pq = new PriorityQueue<int, int>();
        foreach (int n in nums)
            Add(n);
    }
    
    public int Add(int val) {
        if (_pq.Count < _k)
            _pq.Enqueue(val, val);
        else if (val > _pq.Peek())
        {
            _pq.Dequeue();
            _pq.Enqueue(val, val);
        }
        return _pq.Peek();
    }
}
