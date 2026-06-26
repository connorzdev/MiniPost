import { TouchableOpacity } from "react-native";
import { Moon, Sun } from "lucide-react-native";
import { Theme, useTheme } from "@/providers/ThemeProvider";
import { useEffect } from "react";

export function ToggleThemeButton() {
  const { theme, toggleTheme } = useTheme();

  return (
    <TouchableOpacity
      className={"h-12 w-12 p-4 mr-2 items-center justify-center"}
      onPress={toggleTheme}
    >
      {theme === Theme.dark ? <Sun color={"#fff"} /> : <Moon />}
    </TouchableOpacity>
  );
}
