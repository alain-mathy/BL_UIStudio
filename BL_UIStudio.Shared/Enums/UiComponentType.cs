using System;
using System.Collections.Generic;
using System.Text;

namespace BL_UIStudio.Shared.Enums
{
    public enum UiComponentType
    {
        // --- 1. Mise en page & Conteneurs ---
        Row,
        Column,
        Card,
        Form,
        Alert,
        Divider,
        Accordion,
        AccordionItem,
        Tabs,
        TabItem,
        Stepper,
        StepItem,
        Modal,

        // --- 2. Typographie, Médias & Données ---
        Heading,
        Text,
        Badge,
        ProgressBar,
        Toast,
        ChartBar,
        ChartDonut,
        Table,
        QuickGrid,
        Pagination,

        // --- 3. Formulaires & Actions ---
        InputText,
        InputTextArea,
        InputInt,
        InputDecimal,
        InputDate,
        InputTime,
        InputDateTime,
        InputCheckbox,
        InputSelect,
        InputRadioGroup,
        InputFile,
        SearchBox,
        DropdownMenu,
        Button
    }

}
