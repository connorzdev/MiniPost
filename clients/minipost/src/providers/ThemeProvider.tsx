import { createContext, ReactNode, useContext, useState } from "react";
import { colorScheme } from "nativewind";
import { StatusBar } from "expo-status-bar";
import { ThemeProvider as ExpoThemeProvider } from "expo-router/react-navigation";
import { NAV_THEME } from "@/constants/theme";

export enum Theme {
  light = "light",
  dark = "dark",
}

type ThemeProviderProps = {
  children: ReactNode;
};

type ThemeContextType = {
  theme: Theme;
  toggleTheme: () => void;
};

export const ThemeContext = createContext<ThemeContextType>({
  theme: Theme.light,
  toggleTheme: () => {},
});

export function ThemeProvider({ children }: ThemeProviderProps) {
  const [currentTheme, setCurrentTheme] = useState<Theme>(Theme.light);

  function toggleTheme() {
    const newTheme = currentTheme === Theme.light ? Theme.dark : Theme.light;
    setCurrentTheme(newTheme);
    colorScheme.set(newTheme);
  }

  return (
    <ThemeContext value={{ theme: currentTheme, toggleTheme }}>
      <ExpoThemeProvider value={NAV_THEME[currentTheme]}>
        <StatusBar style={currentTheme === Theme.dark ? "light" : "dark"} />
        {children}
      </ExpoThemeProvider>
    </ThemeContext>
  );
}

export function useTheme() {
  const context = useContext(ThemeContext);
  if (!context) throw new Error("useTheme must be used within ThemeProvider");
  return context;
}
