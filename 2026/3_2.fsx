(*
--- Day 3: Foggy Forest ---
The train comes to a stop in a large, misty forest. The Elves are here for 
petrichor, and they need the highest quality petrichor possible. The best 
petrichor comes from natural forests, but the Elves are having trouble 
remembering whether this part of the forest is natural or artificial.

The local afforestation protocols call for trees in artificial forests to 
be somewhat evenly spaced, causing them to sometimes appear in predictable 
arrangements. Even if the forest has been left unattended for a while, 
these predictable arrangements can sometimes still be detected.

That's where you come in. The Elves hand you a map of all of the trees 
in the area (your puzzle input).

The map is a grid where each position either contains a tree (#) or just
 ground (.). Your job is to count the number of times that four trees 
 occur exactly at the four corners of a grid-aligned square.

For example, each of these small maps contains one square:

#...#
.....
.....
.....
#...#

.#..#
.....
.....
.#..#
.....

.....
.....
.##..
.##..
.....

#.###
.##.#
##.##
.#.#.
.##.#

These maps each contain two squares:

#..#
.##.
.##.
#..#

#...#
.....
..#.#
.....
#.#.#

#...#..
.......
..#...#
.......
#...#..
.......
..#...#

.##..
.##.#
.....
#.##.
..##.

This map contains 5 squares (four small and one large):

#.#.#
.....
#.#.#
.....
#.#.#

This map contains 30 squares:

#####
#####
#####
#####
#####

Analyze your map of all the trees in the area. How many squares does the map contain?

--- Part Two ---
As you're finishing your analysis, one of the Elves points out that the local afforestation protocols don't actually require that the trees be planted in a grid-aligned way. The resulting squares might be rotated!

Your job is once again to count squares, but now, you'll need to include squares at any rotation. For example, these maps each contain one square:

#...#       Y,X     Y,X+W       0,0 0,4
.....
..*..
.....
#...#       Y+W,X   Y+W,X+W     4,0 4,4

TL -> Schritt nach links
TR -> Schritt nach unten
BR -> Schritt nach rechts
BL -> Schritt nach oben

#+..#       Y,X+1   Y+1,X+W     0,1 1,4
....+
..*..
+....
#..+#       Y+W-1,X Y+W,X+W-1   3,0 4,3

----

,.#...+     Y,X     Y+1,X+W-1     0,1 1,5 - 1,4     Ursprung der Rotation? TL oder Zentrum?
,....#,
,.....,
,#....,     Y,X-1
,.+.#.+

..#..
.....
#...#
.....
..#..

....#..
.......
#......
.......
......#
.......
..#....

++++#.+
......+
#.....+
+.....+
+.....#
+......
+.#++++
These maps each contain 6 squares (four small squares, a medium square, and a large square):

#..#..#
.......
.......
#..#..#
.......
.......
#..#..#

..#....
....#..
.#....#
...#...
#....#.
..#....
....#..

This map contains 5 squares:

#.###
.##.#
##.##
.#.#.
.##.#
This map contains 196 squares:

#######
#######
#######
#######
#######
#######
#######
Analyze your map again. Allowing for rotated squares, how many squares does the map contain?
*)

open System

// let input =
//     """#######
// #######
// #######
// #######
// #######
// #######
// #######"""

let input = System.IO.File.ReadAllText "2026/3_1.txt"


let m =
    input.ReplaceLineEndings().Split Environment.NewLine
    |> Array.map (fun row -> row.ToCharArray())

type Pos = { Y: int; X: int }

type Square =
    {
        Origin: Pos
        Width: int
        Rotation: int
        PosTL: Pos
        PosTR: Pos
        PosBR: Pos
        PosBL: Pos
    }

// Gibt an ob ein Square an Pos X,Y (Top Left) mit Breite W und Rotation R in Welt M existiert oder nicht.
let isSq (m: char array array) (y: int) (x: int) (w: int) (r: int) =

    let tlY = y
    let tlX = x + r

    let trY = y + r
    let trX = x + w - 1

    let brY = y + w - 1
    let brX = x + w - 1 - r

    let blY = y + w - 1 - r
    let blX = x


    let s =
        tlY < m.Length
        && tlY >= 0
        && tlX < m.Length
        && tlX >= 0
        && trY < m.Length
        && trY >= 0
        && trX < m.Length
        && trX >= 0
        && blY < m.Length
        && blY >= 0
        && blX < m.Length
        && blX >= 0
        && brY < m.Length
        && brY >= 0
        && brX < m.Length
        && brX >= 0
        && m[tlY][tlX] = '#'
        && m[trY][trX] = '#'
        && m[blY][blX] = '#'
        && m[brY][brX] = '#'

    if s then
        //printfn "%A,%A W%A R%A -> %A,%A - %A,%A | %A,%A - %A,%A" y x w r tlY tlX trY trX blY blX brY brX

        Some
            {
                Origin = { Y = y; X = x }
                Width = w
                Rotation = r
                PosTL = { Y = tlY; X = tlX }
                PosTR = { Y = trY; X = trX }
                PosBR = { Y = brY; X = brX }
                PosBL = { Y = blY; X = blX }
            }
    else
        None

let isSameSq (s1: Square) (s2: Square) =
    [ s1.PosTL; s1.PosTR; s1.PosBL; s1.PosBR ]
    @ [ s2.PosTL; s2.PosTR; s2.PosBL; s2.PosBR ]
    |> List.distinct
    |> List.length
        =
        4


let mutable squares: Square list = []

for y = 0 to m.Length do
    for x = 0 to m.Length do
        for w = 2 to m.Length do
            for r = 0 to m.Length do
                match isSq m y x w r with
                | Some s -> squares <- squares @ [ s ]
                | None -> ()


let printSquares squares =
    squares
    |> List.iter (fun s ->
        printfn
            "%d,%d W%d R%d -- %d,%d - %d,%d | %d,%d - %d,%d"
            s.Origin.Y
            s.Origin.X
            s.Width
            s.Rotation
            s.PosTL.Y
            s.PosTL.X
            s.PosTR.Y
            s.PosTR.X
            s.PosBL.Y
            s.PosBL.X
            s.PosBR.Y
            s.PosBR.X)

let filteredSquares =
    squares
    |> Seq.fold
        (fun state s ->
            if List.exists (fun s' -> isSameSq s s') state then
                state
            else
                state @ [ s ])
        []

printSquares filteredSquares
let answer = filteredSquares.Length
