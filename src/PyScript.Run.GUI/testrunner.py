import time
import tkinter as tk
from tkinter import messagebox

def run(inputfile, outputfile):

    root = tk.Tk()
    root.withdraw()  # Hide the main window
    messagebox.showinfo("File Info", f"Input file: {inputfile}\nOutput file: {outputfile}")

    time.sleep(5)   # Simulate some processing time