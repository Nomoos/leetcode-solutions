# Run: dotnet run --project tools/LeetCodeSync -- verify 217
import random


def slow(nums):
    """Compares every pair; fine for the short random arrays below."""
    return any(nums[i] == nums[j] for i in range(len(nums)) for j in range(i + 1, len(nums)))


def run(m):
    s = m.Solution()
    limit = getattr(m, "MAX_TEST_N", None)

    def big(nums):
        return limit is None or len(nums) <= limit

    assert s.containsDuplicate([4, 7, 1, 7]) is True, "7 twice"
    assert s.containsDuplicate([5, 3, 9]) is False, "all distinct"
    assert s.containsDuplicate([-2]) is False, "single element"
    assert s.containsDuplicate([0, 0]) is True, "two equal elements"
    assert s.containsDuplicate([-1, 1]) is False, "x and -x are different values"
    assert s.containsDuplicate([6, 6, 6, 6]) is True, "all equal"
    assert s.containsDuplicate([-10**9, 10**9, -10**9]) is True, "limits of the value range"
    for nums, expected, name in [
        (list(range(100_000)), False, "100,000 distinct values"),
        (list(range(99_999)) + [42], True, "repeat at the very end"),
        (list(range(1_999)) + [7], True, "2,000 values, repeat at the end"),
    ]:
        if big(nums):
            assert s.containsDuplicate(nums) is expected, name

    rnd = random.Random(217)
    for _ in range(500):
        nums = [rnd.randint(-5, 5) for _ in range(rnd.randint(1, 12))]
        assert s.containsDuplicate(nums) == slow(nums), nums
