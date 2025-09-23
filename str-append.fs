\ Takes two strings from the stack and concatenates,
\ placing the string pointer and length back.

\ Sums the length of the strings, puts it in the stack
: cat-len ( *s1 len1 *s2 len2 -- lenr )
  rot 2dup + >r swap rot swap r>
;

: strcat ( *str1 len1 *str2 len2 -- *res lenr )
  2swap cat-len >r r@ allocate drop dup 
  >r over over + >r swap cmove r> r> >r 
  swap cmove r> r>
;

s" Hello, " s" World!" strcat ." result: " type cr
s" Keep it up, " s" ForthBoy" strcat ." result: " type cr

bye \ Exit after printing

\ ------------ Description  ------------
\ 1.It receives 4 values:
\   the address where the first string is
\   the length of the first string
\   the address where the second string is
\   the length of the second string
\ 2.Then, it adds the length of both strings
\ and allocates memory to store the new string.
\ 3.After using ALLOCATE, it will return the
\ memory address where the new string will be and 0.
\ we just DROP that 0.
\ 4. Use CMOVE to copy the characters from
\ the address there the first string is, 
\ the address where the new string will be
\ and the length of the string we are copying.
\ Example: -12233154 -14342322 5 cmove
\     copies 5 elements of whatever is in -12233154 to -14342322
\     -12233154 looks like this: |s|t|r|i|n|g|
                                *
                                
\     -14342322 looks like this: | | | | | | |
\     Remember that, just like in C, a pointer simply points
\     to the address where something is in memory, so those
\     addresses in the stack are pointing to where the list
\     of characters is (where the * is in the example). Now,
\     since were are storing more than one character, the address
\     points where the first element is.
\ 5. Like mentioned before, we need to CMOVE the other string into
\ the address of the new string, so we do the same, BUT! we have to
\ sum the address where the new string is plus the length of the
\ first string we copied. Why? Because, if not, it will just
\ overwrite the first.

\  ----------- Stack effect ------------
\  p1-2 pointer where the string is
\  l1-2 length of the string
\  dl   destination length
\  dp   destination pointer

\  p1 l1 p2 l2             strcat
\  p1 l1 p2 l2             2swap
\  p2 l2 p1 l1             cat_len
\  p2 l2 p1 l1 dl          >r
\  p2 l2 p1 l1             r@
\  p2 l2 p1 l1 dl          allocate
\  p2 l2 p1 l1 dp 0        drop
\  p2 l2 p1 l1 dp          dup
\  p2 l2 p1 l1 dp dp       >r
\  p2 l2 p1 l1 dp          over
\  p2 l2 p1 l1 dp l1       over
\  p2 l2 p1 l1 dp l1 dp    +
\  p2 l2 p1 l1 dp l1+dp    >r
\  p2 l2 p1 l1 dp          swap
\  p2 l2 p1 dp l1          cmove
\  p2 l2                   r>
\  p2 l2 dptr+l1           r>
\  p2 l2 dptr+l1 dptr      >r
\  p2 l2 dptr+l1           swap
\  p2 dptr+l1 l2           cmove r>
\  dptr                    r>
\  dptr dlen
