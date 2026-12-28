import Invitation from "~/components/invitation/Invitation";
import type { Route } from "./+types/invitedRoute";
import zod from "zod";

export async function clientLoader({ }: Route.ClientLoaderArgs) { }

export function ErrorBoundary() {
  return <div>invalid invitation link.</div>
}

export default function invitedRoute({ params }: Route.ComponentProps) {
  const id = zod.coerce.number().int().parse(params.id);
  return <Invitation id={id} />;
}
