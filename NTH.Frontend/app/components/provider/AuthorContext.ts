import { createContext } from "react";
import type { AuthorBasic } from "~/types";

const AuthorContext = createContext<{
  authors: AuthorBasic[],
  setAuthors: React.Dispatch<React.SetStateAction<AuthorBasic[]>>,
  updateAuthorData: () => void,
}>
  ({
    authors: [],
    setAuthors: () => { },
    updateAuthorData: () => { }
  });

export default AuthorContext;
