import { createContext } from "react";
const ErrorContext = createContext((message: string) => { });
export default ErrorContext;
