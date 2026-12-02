public class Solution {
    public ListNode MergeTwoLists(ListNode list1, ListNode list2) {
        ListNode returnListNode = new ListNode(-1);
        ListNode prev = returnListNode;
        while(list1!=null && list2!=null){
            if(list1.val > list2.val){
                prev.next = list2;
                list2 = list2.next;               
            }else{
                prev.next = list1;
                list1 = list1.next;
            }
            prev = prev.next;
        }
        prev.next = list1 == null ? list2 : list1;        
        return returnListNode.next;
    }
}
