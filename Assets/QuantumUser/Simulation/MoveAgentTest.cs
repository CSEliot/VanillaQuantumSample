namespace Quantum
{
    public unsafe class MoveAgentTest : SystemMainThreadFilter<MoveAgentTest.Filter>
    {
        public override void Update(Frame frame, ref Filter filter)
        {
            var frameCount = frame.Number;
            if(frameCount % filter.AgentComponent->frequency == 0)
                filter.PhysicsBody3D->AddForce(filter.AgentComponent->forceVector);
        }

        public struct Filter
        {
            public EntityRef Entity;
            public PhysicsBody3D* PhysicsBody3D;
            public AgentComponent* AgentComponent;
        }
    }
}
