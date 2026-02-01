using System;
using System.Collections.Generic;
using System.Text;

namespace MeSh_;

public record Teacher(String Name,
    DateTime Med1Next, DateTime Med2Next, DateTime Med3Next, 
    DateTime Med1Last, DateTime Med2Last, DateTime Med3Last
    );