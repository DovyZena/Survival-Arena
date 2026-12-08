namespace MyGame.Visitors;

// Visitor: one Visit method for every concrete enemy class.
// T is what the job returns (a snapshot, a list of fragments, true/false).
public interface IEnemyVisitor<T>
{
    T VisitBomb(Bomb bomb);
    T VisitRocket(Rocket rocket);
    T VisitLazer(Lazer lazer);
    T VisitSpaceBomb(SpaceBomb bomb);
    T VisitSpaceRocket(SpaceRocket rocket);
    T VisitSpaceLazer(SpaceLazer lazer);
}
