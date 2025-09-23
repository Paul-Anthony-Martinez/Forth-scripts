\ Takes two strings from the stack and concatenates,
\ placing the string pointer and length back into
\ the stack.

: cat_len ( *str1 len1 *str2 len2 -- lenr )
  rot 2dup + >r swap rot swap r>
;

: strcat ( *str1 str1len *str2 str2len -- *res_str res_len )
  2swap cat_len >r r@ allocate drop dup >r over
  over + >r swap cmove r> r> r> swap cmove r> r>
;

s" Hello, " s" World!" strcat
cr .s 4 spaces 13 type cr 
bye
( returns: ptr len
  p1 l1 p2 l2           strcat
  p1 l1 p2 l2           cat_len
  p1 l1 p2 l2 dlen      alloc
  p1 l1 p2 l2 dptr 0    drop
  p1 l1 p2 l2 dptr      >r
  p1 l1 p2 l2           2swap
  p2 l2 p1 l1           r@
  p2 l2 p1 l1 dptr      swap
  p2 l2 p1 dptr l1      cmove 
  p2 l2                 r@
  p2 l2 dptr            5
  p2 l2 dptr 5          +
  p2 l2 dptr+5          swap
  p2 dptr+5 l2          cmove
  -- --     --          r>
  dptr
)

\ order: dlen dptr dptr+l1 l2 dptr p2
