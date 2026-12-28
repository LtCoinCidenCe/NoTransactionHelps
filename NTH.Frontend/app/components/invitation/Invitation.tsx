import { useSearchParams } from "react-router";

const defaultInvalidToken = "defaultInvalidToken";

const Invitation: React.FC<{ id: number }> = ({ id }) => {
  const [urlSearchParams] = useSearchParams({ token: defaultInvalidToken });
  const token = urlSearchParams.get("token");
  if (!token || token === defaultInvalidToken)
    throw new Error("");
  return <div>Invitation works! id is {id}! query token is {token}</div>
}

export default Invitation;
