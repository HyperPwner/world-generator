using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//based on code available at: https://github.com/cybercritic/City-Generator and http://geomalgorithms.com/a05-_intersect-1.html
public static class Segmentation
{
    //return perpendicular product
    private static float Perpendicular(Vector2 u, Vector2 v)
    {
        float perp = ((u).x * (v).y - (u).y * (v).x);
        return perp;
    }

    //Find 2D intersection of 2 segments
    //intersect0 = intersect point
    //intersect1 = end of intersect segment

    //If there is an overlap in the segment between intersect0 and intersect1, return 2
    //else, if there is an intersection in a single point, return 1
    //else there is no intersect so return 0
    public static int IntersectTwoSegments(LineSegment segment1, LineSegment segment2, out Vector2 intersect0, out Vector2 intersect1)
    {
        Vector2 u = segment1.v2PointB - segment1.v2PointA;
        Vector2 v = segment2.v2PointB - segment2.v2PointA;
        Vector2 w = segment1.v2PointA - segment2.v2PointA;
        float D = Perpendicular(u, v);

        intersect0 = Vector2.zero;
        intersect1 = Vector2.zero;

        if (Mathf.Abs(D) < 0.01f) //If segments are parallel
        {
            if (Perpendicular(u, w) != 0 || Perpendicular(v, w) != 0) //If segment1 and segment2 are not collinear
            {
                return 0; //no intersection
            }
            else //if they are collinear
            {
                //else, if they aren't, are they degenerate points?
                float du = Vector2.Dot(u, u);
                float dv = Vector2.Dot(v, v);
                if (du == 0 && dv == 0) //if both segments are points
                {
                    if (segment1.v2PointA != segment2.v2PointA) //are they distinct points?
                    {
                        return 0; //no intersection
                    }
                    else
                    {
                        //same point
                        intersect0 = segment1.v2PointA;
                        return 1; //intersection in a single point
                    }

                }
                if (du == 0) //if segment1 is a single point
                {
                    if (IsInSegment(segment1.v2PointA, segment2)) // but it is not in segment2
                    {
                        return 0; //no intersection
                    }
                    else
                    {
                        intersect0 = segment1.v2PointA;
                        return 1; //intersection in a single point
                    }
                }
                if (dv == 0) //if segment2 is a single point
                {
                    if (IsInSegment(segment2.v2PointA, segment1)) //but it isn't in segment1
                    {
                        return 0; //no intersection
                    }
                    else
                    {
                        intersect0 = segment2.v2PointA;
                        return 1; //intersection in a single point
                    }


                }

                float t0, t1;
                Vector2 w2 = segment1.v2PointB - segment2.v2PointA;
                if (v.x != 0)
                {
                    t0 = w.x / v.x;
                    t1 = w2.x / v.x;
                }
                else
                {
                    t0 = w.y / v.y;
                    t1 = w2.y / v.y;
                }
                if (t0 > t1)
                {
                    //if t0 is greater than t1, swap values
                    float t = t0;
                    t0 = t1;
                    t1 = t;
                }
                if (t0 > 1 || t1 < 0)
                {
                    return 0; //no intersection
                }
                t0 = t0 < 0 ? 0 : t0;
                t1 = t1 > 1 ? 1 : t1;
                if (t0 == t1)
                {
                    intersect0 = segment2.v2PointA + t0 * v;
                    return 1; //intersection in a single point
                }
                intersect0 = segment2.v2PointA + t0 * v;
                intersect1 = segment2.v2PointA + t1 * v;
                return 2; //overlap in segment
            }
        }

        //the segments are skew and may intersect

        //get intersect parameter for segment1
        float sI = Perpendicular(v, w) / D;
        if (sI < 0 || sI > 1)
        {
            return 0; //no intersection
        }

        //get intersect parameter for segment2
        float tI = Perpendicular(u, w) / D;
        if (tI < 0 || tI > 1)
        {
            return 0; //no intersection
        }

        intersect0 = segment1.v2PointA + sI * u;
        return 1; //intersection in a single point
    }

    //overload for Road Segments
    public static int IntersectTwoSegments(Segment segment1, Segment segment2, out Vector2 intersect0, out Vector2 intersect1)
    {
        Vector2 u = segment1.pointB.v2Point - segment1.pointA.v2Point;
        Vector2 v = segment2.pointB.v2Point - segment2.pointA.v2Point;
        Vector2 w = segment1.pointA.v2Point - segment2.pointA.v2Point;
        float D = Perpendicular(u, v);

        intersect0 = Vector2.zero;
        intersect1 = Vector2.zero;

        if (Mathf.Abs(D) < 0.01f) //If segments are parallel
        {
            if (Perpendicular(u, w) != 0 || Perpendicular(v, w) != 0) //If segment1 and segment2 are not collinear
            {
                return 0; //no intersection
            }
            else //if they are collinear
            {
                //else, if they aren't, are they degenerate points?
                float du = Vector2.Dot(u, u);
                float dv = Vector2.Dot(v, v);
                if (du == 0 && dv == 0) //if both segments are points
                {
                    if (segment1.pointA.v2Point != segment2.pointA.v2Point) //are they distinct points?
                    {
                        return 0; //no intersection
                    }
                    else
                    {
                        //same point
                        intersect0 = segment1.pointA.v2Point;
                        return 1; //intersection in a single point
                    }

                }
                if (du == 0) //if segment1 is a single point
                {
                    if (IsInSegment(segment1.pointA, segment2)) // but it is not in segment2
                    {
                        return 0; //no intersection
                    }
                    else
                    {
                        intersect0 = segment1.pointA.v2Point;
                        return 1; //intersection in a single point
                    }
                }
                if (dv == 0) //if segment2 is a single point
                {
                    if (IsInSegment(segment2.pointA, segment1)) //but it isn't in segment1
                    {
                        return 0; //no intersection
                    }
                    else
                    {
                        intersect0 = segment2.pointA.v2Point;
                        return 1; //intersection in a single point
                    }
                }

                float t0, t1;
                Vector2 w2 = segment1.pointB.v2Point - segment2.pointA.v2Point;
                if (v.x != 0)
                {
                    t0 = w.x / v.x;
                    t1 = w2.x / v.x;
                }
                else
                {
                    t0 = w.y / v.y;
                    t1 = w2.y / v.y;
                }
                if (t0 > t1)
                {
                    //if t0 is greater than t1, swap values
                    float t = t0;
                    t0 = t1;
                    t1 = t;
                }
                if (t0 > 1 || t1 < 0)
                {
                    return 0; //no intersection
                }
                t0 = t0 < 0 ? 0 : t0;
                t1 = t1 > 1 ? 1 : t1;
                if (t0 == t1)
                {
                    intersect0 = segment2.pointA.v2Point + t0 * v;
                    return 1; //intersection in a single point
                }
                intersect0 = segment2.pointA.v2Point + t0 * v;
                intersect1 = segment2.pointA.v2Point + t1 * v;
                return 2; //overlap in segment
            }
        }

        //the segments are skew and may intersect

        //get intersect parameter for segment1
        float sI = Perpendicular(v, w) / D;
        if (sI < 0 || sI > 1)
        {
            return 0; //no intersection
        }

        //get intersect parameter for segment2
        float tI = Perpendicular(u, w) / D;
        if (tI < 0 || tI > 1)
        {
            return 0; //no intersection
        }

        intersect0 = segment1.pointA.v2Point + sI * u;
        return 1; //intersection in a single point
    }

    //Return true if point is inside segment, else return false
    public static bool IsInSegment(Vector2 point, LineSegment segment)
    {
        if (segment.v2PointA.x != segment.v2PointB.x)
        {    //segment is not vertical, test x co-ordinate
            if (segment.v2PointA.x <= point.x && point.x <= segment.v2PointB.x)
            {
                return true; //point is inside segment
            }
            if (segment.v2PointA.x >= point.x && point.x >= segment.v2PointB.x)
            {
                return true; //point is inside segment
            }
        }
        else
        {    //segment is vertical, test y co-ordinate of point
            if (segment.v2PointA.y <= point.y && point.y <= segment.v2PointB.y)
            {
                return true; //point is inside segment
            }
            if (segment.v2PointA.y >= point.y && point.y >= segment.v2PointB.y)
            {
                return true; //point is inside segment
            }
        }
        return false; //point is not inside segment
    }

    //overload for Road Segments
    public static bool IsInSegment(Point point, Segment segment)
    {
        if (segment.pointA.v2Point.x != segment.pointB.v2Point.x)
        {    //segment is not vertical, test x co-ordinate
            if (segment.pointA.v2Point.x <= point.v2Point.x && point.v2Point.x <= segment.pointB.v2Point.x)
            {
                return true; //point is inside segment
            }
            if (segment.pointA.v2Point.x >= point.v2Point.x && point.v2Point.x >= segment.pointB.v2Point.x)
            {
                return true; //point is inside segment
            }
        }
        else
        {    //segment is vertical, test y co-ordinate of point
            if (segment.pointA.v2Point.y <= point.v2Point.y && point.v2Point.y <= segment.pointB.v2Point.y)
            {
                return true; //point is inside segment
            }
            if (segment.pointA.v2Point.y >= point.v2Point.y && point.v2Point.y >= segment.pointB.v2Point.y)
            {
                return true; //point is inside segment
            }
        }
        return false; //point is not inside segment
    }
}
