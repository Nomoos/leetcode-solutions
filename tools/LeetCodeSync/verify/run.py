"""Runs Python solutions against a tests.py file (called by tools/LeetCodeSync -- verify).

    python -I run.py <tests.py> <solution.py>...

tests.py defines run(m), where m holds everything the solution file defines (m.Solution, or a
design class such as m.ParkingSystem). The helpers below are available to both files without
imports, as on LeetCode.
"""

import bisect
import collections
import functools
import heapq
import importlib.util
import itertools
import math
import sys
import traceback
import types
import typing


class ListNode:
    def __init__(self, val=0, next=None):
        self.val = val
        self.next = next


class TreeNode:
    def __init__(self, val=0, left=None, right=None):
        self.val = val
        self.left = left
        self.right = right


def linked(*values):
    head = None
    for v in reversed(values):
        head = ListNode(v, head)
    return head


def values(head):
    out = []
    while head:
        out.append(head.val)
        head = head.next
    return out


def tree(*values):
    """A tree from LeetCode's level-order notation, e.g. tree(3, 9, 20, None, None, 15, 7)."""
    if not values or values[0] is None:
        return None
    root = TreeNode(values[0])
    queue = collections.deque([root])
    i = 1
    while i < len(values):
        node = queue.popleft()
        if values[i] is not None:
            node.left = TreeNode(values[i])
            queue.append(node.left)
        if i + 1 < len(values) and values[i + 1] is not None:
            node.right = TreeNode(values[i + 1])
            queue.append(node.right)
        i += 2
    return root


HELPERS = dict(ListNode=ListNode, TreeNode=TreeNode, linked=linked, values=values, tree=tree)
LEETCODE_GLOBALS = dict(
    List=typing.List, Optional=typing.Optional, Dict=typing.Dict, Set=typing.Set, Tuple=typing.Tuple,
    collections=collections, deque=collections.deque, Counter=collections.Counter,
    defaultdict=collections.defaultdict, heapq=heapq, math=math, bisect=bisect,
    functools=functools, itertools=itertools, inf=math.inf, cache=functools.cache,
)


def load_solution(path):
    ns = dict(LEETCODE_GLOBALS, **HELPERS, __name__="solution")
    with open(path, encoding="utf-8") as f:
        exec(compile(f.read(), path, "exec"), ns)
    return types.SimpleNamespace(**ns)


def load_tests(path):
    spec = importlib.util.spec_from_file_location("tests", path)
    module = importlib.util.module_from_spec(spec)
    for name, value in HELPERS.items():
        setattr(module, name, value)
    spec.loader.exec_module(module)
    return module


def main(tests_path, solution_paths):
    tests = load_tests(tests_path)
    failed = 0
    for path in solution_paths:
        try:
            tests.run(load_solution(path))
            print(f"pass      {path}")
        except AssertionError as e:
            failed += 1
            frame = traceback.extract_tb(e.__traceback__)[-1]
            detail = str(e) or frame.line
            print(f"FAIL      {path}: {tests_path}:{frame.lineno}: {detail}")
        except Exception:
            failed += 1
            print(f"FAIL      {path}:\n{traceback.format_exc()}")
    return failed


if __name__ == "__main__":
    sys.exit(1 if main(sys.argv[1], sys.argv[2:]) else 0)
