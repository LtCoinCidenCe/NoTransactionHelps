import { createContext } from "react";

const template = { jwt: "", expireTime: new Date(1990, 2, 3), userIdentifier: "" };
const JWTContext = createContext(template);
export default JWTContext;
