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
*)

open System

// let input =
//     """#...#
// .....
// .....
// .....
// #...#"""

// let input =
//     """.#..#
// .....
// .....
// .#..#
// ....."""

// let input =
//     """#####
// #####
// #####
// #####
// #####"""

let input = System.IO.File.ReadAllText "2026/3_1.txt"

let inputLEN = input.ReplaceLineEndings()

let dim = inputLEN.IndexOf(Environment.NewLine)

let inputFlat = inputLEN.Replace(Environment.NewLine, "")

type Pos2 = { X: int; Y: int }
type Pos1 = { N: int }
type Square = { TL: Pos2; W: int }

// Translates a 2d position into a 1d position
let p2to1 p = { N = p.X + p.Y * dim }

// Translates a 1d position into a 2d position
let p1to2 p = { X = p.N % dim; Y = p.N / dim }

// let getRow p =
//     let p' = p2to1 { p with X = 0 }
//     inputFlat.Substring(p'.N, dim)

let getCandidates (p: Pos1) =
    if inputFlat[p.N] <> '#' then
        []
    else
        let p2 = p1to2 p
        let r0 = p2to1 { p2 with X = 0 }

        // Restliche Zeile nach dem # Zeichen
        let r = inputFlat[r0.N .. r0.N + dim][p2.X + 1 ..]

        r.ToCharArray()
        |> Array.mapi (fun i v -> i, v)
        |> Array.choose (fun (i, v) -> if v = '#' then Some { TL = p2; W = i + 1 } else None)
        |> Array.filter (fun c -> c.TL.X + c.W < dim && c.TL.Y + c.W < dim)
        |> List.ofArray

let allCandidates =
    inputFlat.ToCharArray()
    |> Array.mapi (fun n _ -> getCandidates { N = n })
    |> Array.fold (fun s v -> s @ v) []

let testCandidate (s: Square) =
    let trP = p2to1 { s.TL with X = s.TL.X + s.W }
    let blP = p2to1 { s.TL with Y = s.TL.Y + s.W }

    let brP =
        p2to1
            { s.TL with
                X = s.TL.X + s.W
                Y = s.TL.Y + s.W
            }

    let vtr = inputFlat[trP.N]
    let vbl = inputFlat[blP.N]
    let vbr = inputFlat[brP.N]

    vtr = '#' && vbl = '#' && vbr = '#'

let realCandidates = allCandidates |> List.filter testCandidate |> List.length

// val realCandidates: int = 331
