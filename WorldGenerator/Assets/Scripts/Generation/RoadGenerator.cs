using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//based on code available at: https://github.com/cybercritic/City-Generator

public class Network
{
    public List<Segment> allSegments; //All segments of the road
    public List<Intersection> allIntersections; //all intersections of the road
    public float fScale;
    public const float fShortCutoff = 5.5f;
    public const float fCloseCutoff = 7.5f;

    public Network(float scale)
    {
        allSegments = new List<Segment>();
        allIntersections = new List<Intersection>();

        fScale = scale;
    }

    public void SplitSegments(int level = 0)
    {
        List<Segment> segments = new List<Segment>(this.allSegments);
        for (int i = 0; i < segments.Count; i++)
        {
            if (segments[i].iLevel == level)
            {
                SplitSegment(segments[i]);
            }
        }
    }

    private void SplitSegment(Segment segment)
    {
        //get split ratio
        float splitDistance = Random.Range(0.33f, 0.66f);

        //get split distance
        Vector3 p1 = new Vector3(segment.pointA.v2Point.x, 0, segment.pointA.v2Point.y);
        Vector3 p2 = new Vector3(segment.pointB.v2Point.x, 0, segment.pointB.v2Point.y);
        float length = Vector3.Distance(p1, p2);
        length *= splitDistance;

        //get direction vector for segment
        Vector3 direction = (p1 - p2).normalized;

        //get new point and patch the segment
        Vector3 newPoint = p2 + (direction * length);

        //calaculate other new point
        Vector3 per = Vector3.Cross(p1 - p2, Vector3.down).normalized;
        float newLength = fScale / ((segment.iLevel + 1) * Random.Range(1f, 2f));
        Vector3 newPointEnd = newPoint + (per * newLength);

        //add new segment
        Segment newSegment = new Segment(new Point(new Vector2(newPoint.x, newPoint.z), null), new Point(new Vector2(newPointEnd.x, newPointEnd.z), null), segment.iLevel + 1);

        //calaculate other new point
        Vector3 perA = Vector3.Cross(p1 - p2, Vector3.down).normalized * -1;
        Vector3 newPointEndOther = newPoint + (perA * newLength);
        Segment newSegmentOther = new Segment(new Point(new Vector2(newPoint.x, newPoint.z), null), new Point(new Vector2(newPointEndOther.x, newPointEndOther.z), null), segment.iLevel + 1);

        //check what segments to add and add them
        bool segment1 = false;
        bool segment2 = false;

        bool with1 = this.SegmentWithin(newSegment, fCloseCutoff);
        bool with2 = this.SegmentWithin(newSegmentOther, fCloseCutoff);

        if (!with1)
        {
            Vector2 intersection = Vector3.zero;
            Segment other = null;

            int iCount = SegmentIntersection(newSegment, out intersection, out other, segment);

            if (iCount <= 1)
            {
                allSegments.RemoveAll(p => p.IsEqual(newSegment));
                allSegments.Add(newSegment);
                segment1 = true;
            }

            if (iCount == 1)
            {
                Segment[] segmentsA = PatchSegment(other, new Point(intersection, other));
                Segment[] segmentsB = PatchSegment(newSegment, new Point(intersection, newSegment));

                //kill very short dead-ends
                bool sa = segmentsA[0].LengthOfSegment() > fShortCutoff;
                bool sb = segmentsA[1].LengthOfSegment() > fShortCutoff;
                bool sc = segmentsB[0].LengthOfSegment() > fShortCutoff;
                bool sd = segmentsB[1].LengthOfSegment() > fShortCutoff;

                List<Point> points = new List<Point>();
                if (sa)
                {
                    points.Add(segmentsA[0].pointB);
                }
                else
                {
                    allSegments.RemoveAll(p => p.IsEqual(segmentsA[0]));
                }

                if (sb)
                {
                    points.Add(segmentsA[1].pointB);
                }
                else
                {
                    allSegments.RemoveAll(p => p.IsEqual(segmentsA[1]));
                }

                if (sc)
                {
                    points.Add(segmentsB[0].pointB);
                }
                else
                {
                    allSegments.RemoveAll(p => p.IsEqual(segmentsB[0]));
                }

                if (sd)
                {
                    points.Add(segmentsB[1].pointB);
                }
                else
                {
                    allSegments.RemoveAll(p => p.IsEqual(segmentsB[1]));
                }
                Intersection inter = new Intersection(points);
                allIntersections.Add(inter);
            }
        }

        //other side of intersection
        if (!with2)
        {
            Vector2 intersection = Vector3.zero;
            Segment other = null;

            int iCount = SegmentIntersection(newSegmentOther, out intersection, out other, segment);

            if (iCount <= 1)
            {
                allSegments.RemoveAll(p => p.IsEqual(newSegmentOther));
                allSegments.Add(newSegmentOther);
                segment2 = true;
            }

            if (iCount == 1)
            {
                Segment[] segmentsA = PatchSegment(other, new Point(intersection, other));
                Segment[] segmentsB = PatchSegment(newSegmentOther, new Point(intersection, newSegmentOther));

                //kill very short dead-ends
                bool sa = segmentsA[0].LengthOfSegment() > fShortCutoff;
                bool sb = segmentsA[1].LengthOfSegment() > fShortCutoff;
                bool sc = segmentsB[0].LengthOfSegment() > fShortCutoff;
                bool sd = segmentsB[1].LengthOfSegment() > fShortCutoff;

                List<Point> points = new List<Point>();
                if (sa)
                {
                    points.Add(segmentsA[0].pointB);
                }
                else
                {
                    allSegments.RemoveAll(p => p.IsEqual(segmentsA[0]));
                }

                if (sb)
                {
                    points.Add(segmentsA[1].pointB);
                }
                else
                {
                    allSegments.RemoveAll(p => p.IsEqual(segmentsA[1]));
                }

                if (sc)
                {
                    points.Add(segmentsB[0].pointB);
                }
                else
                {
                    allSegments.RemoveAll(p => p.IsEqual(segmentsB[0]));
                }

                if (sd)
                {
                    points.Add(segmentsB[1].pointB);
                }
                else
                {
                    allSegments.RemoveAll(p => p.IsEqual(segmentsB[1]));
                }

                Intersection inter = new Intersection(points);
                allIntersections.Add(inter);
            }
        }

        if (segment1 || segment2)
        {
            Segment[] segments = PatchSegment(segment, new Point(new Vector2(newPoint.x, newPoint.z), segment));

            if (segment1 && segment2)
            {
                Intersection inter = new Intersection(new List<Point> { segments[0].pointB, segments[1].pointB, newSegment.pointA, newSegmentOther.pointA });
                allIntersections.Add(inter);
            }
            else if (segment1)
            {
                Intersection inter = new Intersection(new List<Point> { segments[0].pointB, segments[1].pointB, newSegment.pointA });
                allIntersections.Add(inter);
            }
            else if (segment2)
            {
                Intersection inter = new Intersection(new List<Point> { segments[0].pointB, segments[1].pointB, newSegmentOther.pointA });
                allIntersections.Add(inter);
            }
        }
    }

    //http://geomalgorithms.com/a02-_lines.html#Distance-to-Ray-or-Segment

    //Returns distance between a point and a segment
    private float DistPointSegment(Point point, Segment segment)
    {
        Vector2 v = segment.pointB.v2Point - segment.pointA.v2Point;
        Vector2 w = point.v2Point - segment.pointA.v2Point;

        float c1 = Vector2.Dot(w, v);
        if (c1 <= 0)
            return Vector2.Distance(point.v2Point, segment.pointA.v2Point);

        float c2 = Vector2.Dot(v, v);
        if (c2 <= c1)
            return Vector2.Distance(point.v2Point, segment.pointB.v2Point);

        float b = c1 / c2;
        Vector2 Pb = segment.pointA.v2Point + (v * b);
        return Vector2.Distance(point.v2Point, Pb);
    }

    private int SegmentIntersection(Segment segment, out Vector2 intersection, out Segment other, Segment skip)
    {
        intersection = Vector2.zero;
        other = null;

        Vector2 tmp = Vector2.zero;
        Vector2 interTmp = Vector3.zero;

        int count = 0;
        // foreach (RoadSegment seg in this.RoadSegments)
        for (int i = 0; i < allSegments.Count; i++)
        {
            Segment seg = allSegments[i];
            if (seg.IsEqual(skip))
                continue;
            else if (Vector2.Distance(seg.pointA.v2Point, segment.pointA.v2Point) < 0.01f || Vector2.Distance(seg.pointB.v2Point, segment.pointB.v2Point) < 0.01f)
                continue;
            else if (Vector2.Distance(seg.pointA.v2Point, segment.pointB.v2Point) < 0.01f || Vector2.Distance(seg.pointB.v2Point, segment.pointA.v2Point) < 0.01f)
                continue;
            else if (Segmentation.IntersectTwoSegments(segment, seg, out interTmp, out tmp) != 0)
            {
                other = seg;
                intersection = new Vector2(interTmp.x, interTmp.y);
                count++;
            }
        }
        return count;
    }

    private bool SegmentWithin(Segment segment, float max)
    {
        foreach (Segment seg in allSegments)
        {
            bool amax = DistPointSegment(seg.pointA, segment) < max;
            bool bmax = DistPointSegment(seg.pointB, segment) < max;

            bool amin = MinPointDistance(seg, segment, max / 1.0f);

            if (amax || bmax || amin)
                return true;
        }

        return false;
    }

    private bool MinPointDistance(Segment a, Segment b, float min)
    {
        if (Vector2.Distance(a.pointA.v2Point, b.pointA.v2Point) < min)
        {
            return true;
        }
        if (Vector2.Distance(a.pointA.v2Point, b.pointB.v2Point) < min)
        {
            return true;
        }
        if (Vector2.Distance(a.pointB.v2Point, b.pointA.v2Point) < min)
        {
            return true;
        }
        if (Vector2.Distance(a.pointB.v2Point, b.pointB.v2Point) < min)
        {
            return true;
        }
        return false;
    }

    private Segment[] PatchSegment(Segment segment, Point newPoint)
    {
        allSegments.RemoveAll(p => p.IsEqual(segment));

        Segment left = new Segment(segment.pointA, new Point(newPoint.v2Point), segment.iLevel);
        Segment right = new Segment(segment.pointB, new Point(newPoint.v2Point), segment.iLevel);

        allSegments.Add(left);
        allSegments.Add(right);

        return new Segment[] { left, right };
    }

    public void AddCityCentreX(Vector2 center, float angle)
    {
        Quaternion rotation = Quaternion.Euler(0, 0, angle);

        Point a = new Point();
        a.v2Point = rotation * center;
        Point b = new Point();
        b.v2Point = rotation * (new Vector2(fScale, 0) + center);

        Point c = new Point();
        c.v2Point = rotation * center;
        Point d = new Point();
        d.v2Point = rotation * (new Vector2(0, fScale) + center);

        Point e = new Point();
        e.v2Point = rotation * center;
        Point f = new Point();
        f.v2Point = rotation * (new Vector2(-fScale, 0) + center);

        Point g = new Point();
        g.v2Point = rotation * center;
        Point h = new Point();
        h.v2Point = rotation * (new Vector2(0, -fScale) + center);

        Segment rA = new Segment(a, b, 0);
        Segment rB = new Segment(c, d, 0);
        Segment rC = new Segment(e, f, 0);
        Segment rD = new Segment(g, h, 0);

        allSegments.AddRange(new Segment[] { rA, rB, rC, rD });

        Intersection iA = new Intersection(new List<Point>() { rA.pointA, rB.pointA, rC.pointA, rD.pointA });
        allIntersections.Add(iA);
    }

    public void AddCityCentreY(Vector2 center, float angle)
    {
        Quaternion rotation = Quaternion.Euler(0, 0, angle);

        Point a = new Point();
        a.v2Point = rotation * center;
        Point b = new Point();
        b.v2Point = rotation * (new Vector2(this.fScale, 0) + center);

        Quaternion localA = Quaternion.Euler(0, 0, 120f);
        Point c = new Point();
        c.v2Point = rotation * center;
        Point d = new Point();
        d.v2Point = localA * rotation * (new Vector2(this.fScale, 0) + center);

        Quaternion localB = Quaternion.Euler(0, 0, 240f);
        Point e = new Point();
        e.v2Point = rotation * center;
        Point f = new Point();
        f.v2Point = localB * rotation * (new Vector2(this.fScale, 0) + center);

        Segment rA = new Segment(a, b, 0);
        Segment rB = new Segment(c, d, 0);
        Segment rC = new Segment(e, f, 0);

        allSegments.AddRange(new Segment[] { rA, rB, rC });

        Intersection iA = new Intersection(new List<Point>() { rA.pointA, rB.pointA, rC.pointA });
        allIntersections.Add(iA);
    }

    public void AddCityCentreO(Vector2 center, float angle)
    {
        angle = 360f / 8f;
        Segment last = null;
        Segment first = null;
        for (int i = 0; i < 8; i++)
        {
            Quaternion rotationA = Quaternion.Euler(0, 0, angle * i);
            Quaternion rotationB = Quaternion.Euler(0, 0, angle * (i + 1));

            Point a = new Point();
            a.v2Point = rotationA * (new Vector2(this.fScale / 2.5f, 0) + center);
            Point b = new Point();
            b.v2Point = rotationB * (new Vector2(this.fScale / 2.5f, 0) + center);

            Segment rA = new Segment(a, b, 0);
            allSegments.Add(rA);
            if (first == null)
            {
                first = rA;
            }

            if (last != null)
            {
                Intersection iA = new Intersection(new List<Point>() { rA.pointA, last.pointA });
                allIntersections.Add(iA);
            }
            last = rA;
        }

        Intersection iB = new Intersection(new List<Point>() { first.pointA, last.pointA });
        allIntersections.Add(iB);
    }
}

public class Segment
{
    public Point pointA;
    public Point pointB;

    public int iLevel;
    public Segment(Point a, Point b, int level)
    {
        pointA = new Point(a.v2Point, this);
        pointB = new Point(b.v2Point, this);

        iLevel = level;
    }

    //given one point of segment, return the second point
    public Point GetOtherPoint(Point known)
    {
        Point other = pointA.Equals(known) ? pointB : pointA;
        return other;
    }

    //get the length of the segment
    public float LengthOfSegment()
    {
        return Vector2.Distance(pointA.v2Point, pointB.v2Point);
    }

    //convert Vector2 point to Vector3
    public Vector3 ToVector3(bool first) //if first is true, get Vector3 of Point A, else get Vector3 of PointB
    {
        if (first)
        {
            return new Vector3(pointA.v2Point.x, 0, pointA.v2Point.y);
        }
        else
        {
            return new Vector3(pointB.v2Point.x, 0, pointB.v2Point.y);
        }
    }

    //return whether two segments are equal
    public bool IsEqual(Segment segment)
    {
        if (pointA.Equals(segment.pointA) && pointB.Equals(segment.pointB))
        {
            return true;
        }
        else if (pointA.Equals(segment.pointB) && pointB.Equals(segment.pointA))
        {
            return true;
        }
        return false;
    }
}

public class Point
{
    public Vector2 v2Point;

    public Segment thisSegment;

    public Point() { }

    public Point(Vector2 in_point, Segment in_segment = null)
    {
        v2Point = in_point;
        thisSegment = in_segment;
    }

    public override bool Equals(object obj)
    {
        if (Vector2.Distance((obj as Point).v2Point, v2Point) < 0.01f)
            return true;

        return false;
    }

    public override int GetHashCode()
    {
        return base.GetHashCode();
    }
}